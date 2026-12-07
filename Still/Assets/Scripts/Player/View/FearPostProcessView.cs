using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace Still.Player
{
    ///<summary>
    ///恐怖演出専用のポストプロセス（Global Volumeとは別に、優先度の高いVolumeで上書きする）
    ///</summary>
    // 値が0の効果は上書きしないので、恐怖を感じていない間はGlobal Volumeの見た目がそのまま出る
    [RequireComponent(typeof(Volume))]
    public class FearPostProcessView : MonoBehaviour
    {
        private const float Epsilon = 0.001f;
        private const float VolumePriority = 100f;

        private static readonly int ParameterCount = Enum.GetValues(typeof(FearPostProcessParameter)).Length;

        private VolumeProfile _profile;
        private Vignette _vignette;
        private ColorAdjustments _colorAdjustments;
        private ChromaticAberration _chromaticAberration;
        private FilmGrain _filmGrain;
        private LensDistortion _lensDistortion;
        private Color _flash = Color.clear;
        private Color _sceneColorFilter = Color.white;

        private readonly float[] _base = new float[ParameterCount];
        private readonly float[] _pulse = new float[ParameterCount];
        private readonly float[] _scene = new float[ParameterCount];

        ///<summary>
        ///恐怖の度合いから決まる常時の値を設定する
        ///</summary>
        public void SetBase(FearPostProcessParameter parameter, float value)
        {
            _base[(int)parameter] = value;
        }

        ///<summary>
        ///このフレームだけ一時的に加える値（反応の演出用。毎フレーム呼ぶ）
        ///</summary>
        public void AddPulse(FearPostProcessParameter parameter, float value)
        {
            // 同じ効果に複数の演出が重なったときは、強い方だけを使う
            ref var current = ref _pulse[(int)parameter];
            if (Mathf.Abs(value) > Mathf.Abs(current)) current = value;
        }

        ///<summary>
        ///このフレームだけ画面に色を重ねる（毎フレーム呼ぶ）
        ///</summary>
        public void AddFlash(Color color)
        {
            if (color.a > _flash.a) _flash = color;
        }

        private void Awake()
        {
            var volume = GetComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = VolumePriority;

            _profile = ScriptableObject.CreateInstance<VolumeProfile>();
            _vignette = _profile.Add<Vignette>();
            _colorAdjustments = _profile.Add<ColorAdjustments>();
            _chromaticAberration = _profile.Add<ChromaticAberration>();
            _filmGrain = _profile.Add<FilmGrain>();
            _lensDistortion = _profile.Add<LensDistortion>();
            volume.profile = _profile;
        }

        // 他のVolumeはこのViewより後にAwakeすることがあるので、Startで読む
        private void Start()
        {
            // 以前は効果をかけた瞬間にGlobal Volumeの値（ビネット0.5、彩度-41など）を置き換えてしまい、
            // 驚いた演出の間だけ元々のビネットやフィルムグレインが外れていた。シーンの値に足して使う
            _scene[(int)FearPostProcessParameter.Vignette] = ReadScene<Vignette, float>(c => c.intensity, 0f);
            _scene[(int)FearPostProcessParameter.Saturation] = ReadScene<ColorAdjustments, float>(c => c.saturation, 0f);
            _scene[(int)FearPostProcessParameter.ChromaticAberration] = ReadScene<ChromaticAberration, float>(c => c.intensity, 0f);
            _scene[(int)FearPostProcessParameter.FilmGrain] = ReadScene<FilmGrain, float>(c => c.intensity, 0f);
            _scene[(int)FearPostProcessParameter.LensDistortion] = ReadScene<LensDistortion, float>(c => c.intensity, 0f);
            _sceneColorFilter = ReadScene<ColorAdjustments, Color>(c => c.colorFilter, Color.white);

            // シーンにフィルムグレインが無いときだけ種類を決める（あるときはシーンの粒の種類のまま強める）
            if (Mathf.Abs(_scene[(int)FearPostProcessParameter.FilmGrain]) < Epsilon) _filmGrain.type.Override(FilmGrainLookup.Medium3);
        }

        private void LateUpdate()
        {
            Apply(_vignette.intensity, FearPostProcessParameter.Vignette);
            Apply(_colorAdjustments.saturation, FearPostProcessParameter.Saturation);
            Apply(_chromaticAberration.intensity, FearPostProcessParameter.ChromaticAberration);
            Apply(_filmGrain.intensity, FearPostProcessParameter.FilmGrain);
            Apply(_lensDistortion.intensity, FearPostProcessParameter.LensDistortion);

            _colorAdjustments.colorFilter.overrideState = _flash.a > Epsilon;
            _colorAdjustments.colorFilter.value = _sceneColorFilter * Color.Lerp(Color.white, new Color(_flash.r, _flash.g, _flash.b, 1f), _flash.a);

            Array.Clear(_pulse, 0, _pulse.Length);
            _flash = Color.clear;
        }

        private void OnDestroy()
        {
            if (_profile != null) Destroy(_profile);
        }

        private void Apply(VolumeParameter<float> parameter, FearPostProcessParameter key)
        {
            int index = (int)key;
            float fear = _base[index] + _pulse[index];
            parameter.overrideState = Mathf.Abs(fear) > Epsilon;
            parameter.value = _scene[index] + fear;
        }

        // このVolume以外のGlobal Volumeのうち、優先度が最も高いものの値を読む（どこにも無ければ既定値）
        private TValue ReadScene<TComponent, TValue>(Func<TComponent, VolumeParameter<TValue>> select, TValue fallback)
            where TComponent : VolumeComponent
        {
            var self = GetComponent<Volume>();
            var result = fallback;
            float bestPriority = float.MinValue;
            foreach (var volume in FindObjectsByType<Volume>())
            {
                if (volume == self || !volume.isGlobal || volume.sharedProfile == null || volume.priority < bestPriority) continue;
                if (!volume.sharedProfile.TryGet<TComponent>(out var component) || !component.active) continue;

                var parameter = select(component);
                if (!parameter.overrideState) continue;

                result = parameter.value;
                bestPriority = volume.priority;
            }
            return result;
        }
    }
}
