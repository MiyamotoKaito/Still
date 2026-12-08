using System;
using R3;

namespace Still.Escape
{
    ///<summary>
    ///照明スイッチの点灯状態の変化を通知する
    ///</summary>
    public sealed class LightSwitchModel : IDisposable
    {
        public LightSwitchModel(LightSwitchEntity entity)
        {
            _isOn = new ReactiveProperty<bool>[entity.Count];
            for (int i = 0; i < _isOn.Length; i++) _isOn[i] = new ReactiveProperty<bool>(entity.IsOn(i));
        }

        private readonly ReactiveProperty<bool>[] _isOn;

        ///<summary>
        ///点灯しているか
        ///</summary>
        public ReadOnlyReactiveProperty<bool> IsOn(int index) => _isOn[index];

        ///<summary>
        ///点灯状態を差し替えて通知する
        ///</summary>
        public void SetOn(int index, bool isOn) => _isOn[index].Value = isOn;

        ///<summary>
        ///破棄する
        ///</summary>
        public void Dispose()
        {
            foreach (var isOn in _isOn) isOn.Dispose();
        }
    }
}
