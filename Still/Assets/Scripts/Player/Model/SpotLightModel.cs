using System;
using R3;

namespace Still.Player
{
    ///<summary>
    ///プレイヤーの懐中電灯の点灯状態
    ///</summary>
    public sealed class SpotLightModel : IDisposable
    {
        ///<summary>点いているか</summary>
        public ReadOnlyReactiveProperty<bool> IsOn => _isOn;

        private readonly ReactiveProperty<bool> _isOn = new(false);

        ///<summary>
        ///破棄する
        ///</summary>
        public void Dispose() => _isOn.Dispose();

        ///<summary>
        ///点灯状態を差し替える（Usecaseからだけ呼ぶ）
        ///</summary>
        internal void SetIsOn(bool isOn) => _isOn.Value = isOn;
    }
}
