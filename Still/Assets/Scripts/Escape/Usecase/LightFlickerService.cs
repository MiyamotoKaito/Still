using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Still.Common;
using Still.Utility;
using UnityEngine;

namespace Still.Escape
{
    ///<summary>
    ///恐怖演出のために、近くで点いている照明をちらつかせる
    ///</summary>
    // 見た目だけの演出なので、点灯状態（LightSwitchEntity）は変えず、Viewの光だけを点滅させて最後に元へ戻す
    public sealed class LightFlickerService : IAmbientLightFlicker
    {
        private const int MinIntervalMilliseconds = 40;
        private const int MaxIntervalMilliseconds = 160;

        public LightFlickerService(SceneComponentList<LightSwitch> lightSwitches, LightSwitchUsecase usecase)
        {
            _lightSwitches = lightSwitches.Items;
            _usecase = usecase;
        }

        private readonly IReadOnlyList<LightSwitch> _lightSwitches;
        private readonly LightSwitchUsecase _usecase;

        ///<summary>
        ///指定位置の近くで点いている照明をしばらくちらつかせる
        ///</summary>
        public async UniTask FlickerNearAsync(Vector3 position, float radius, float duration, CancellationToken ct)
        {
            var targets = new List<LightSwitch>();
            for (int i = 0; i < _lightSwitches.Count; i++)
            {
                var view = _lightSwitches[i];
                if (_usecase.IsOn(i) && (view.LightPosition - position).sqrMagnitude <= radius * radius) targets.Add(view);
            }
            if (targets.Count == 0) return;

            try
            {
                float end = Time.time + duration;
                while (Time.time < end)
                {
                    bool isVisible = Random.value > 0.4f;
                    foreach (var target in targets) target.SetLightVisible(isVisible);
                    await UniTask.Delay(Random.Range(MinIntervalMilliseconds, MaxIntervalMilliseconds), cancellationToken: ct);
                }
            }
            finally
            {
                // ちらつき中にスイッチが切り替わっても、その時点の点灯状態の見た目へ戻す
                foreach (var target in targets)
                {
                    if (target != null) target.RestoreLight();
                }
            }
        }
    }
}
