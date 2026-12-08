using Still.Common;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Still.Player
{
    ///<summary>
    ///画面全体に砂嵐を出す（ゲームオーバー用）
    ///</summary>
    // 画面全体を覆うRawImageに付ける。砂嵐の見た目はマテリアルのシェーダー（Still/UI/StaticNoise）が描く
    [RequireComponent(typeof(RawImage), typeof(AudioSource))]
    public class StaticNoiseView : MonoBehaviour, IScreenNoise
    {
        [SerializeField, Tooltip("AudioManagerのSEリストに登録した名前")] private string _soundName = "GameOverNoise";

        private IAudioService _audio;
        private RawImage _image;
        private AudioSource _audioSource;

        ///<summary>
        ///依存を受け取る
        ///</summary>
        [Inject]
        public void Construct(IAudioService audio)
        {
            _audio = audio;
        }

        ///<summary>
        ///砂嵐とノイズ音を即座に出す
        ///</summary>
        public void Show()
        {
            _image.enabled = true;

            // ルートのAudioManagerで鳴らすとタイトルへ戻った後も残るので、このシーンのAudioSourceで鳴らす
            _audio.PlaySe(_soundName, _audioSource);
            _audioSource.spatialBlend = 0f;
        }

        private void Awake()
        {
            _image = GetComponent<RawImage>();
            _audioSource = GetComponent<AudioSource>();
            _image.enabled = false;
        }
    }
}
