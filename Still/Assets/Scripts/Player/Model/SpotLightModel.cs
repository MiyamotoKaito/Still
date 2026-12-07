using System;
using R3;

namespace Still.Player
{
    ///<summary>
    ///懐中電灯の点灯状態の変化を通知する
    ///</summary>
    public sealed class SpotLightModel : IDisposable
    {
        public SpotLightModel(SpotLightEntity entity)
        {
            _isOn = new ReactiveProperty<bool>(entity.IsOn);
        }

        ///<summary>点いているか</summary>
        public ReadOnlyReactiveProperty<bool> IsOn => _isOn;

        private readonly ReactiveProperty<bool> _isOn;

        ///<summary>
        ///点灯状態を差し替えて通知する
        ///</summary>
        public void SetIsOn(bool isOn) => _isOn.Value = isOn;

        ///<summary>
        ///破棄する
        ///</summary>
        public void Dispose() => _isOn.Dispose();
    }
}
