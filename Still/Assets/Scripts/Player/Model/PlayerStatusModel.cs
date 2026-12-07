using System;
using R3;

namespace Still.Player
{
    ///<summary>
    ///SAN値とスタミナの変化を通知する
    ///</summary>
    public sealed class PlayerStatusModel : IDisposable
    {
        public PlayerStatusModel(PlayerStatusEntity entity)
        {
            _san = new ReactiveProperty<SanValue>(entity.San);
            _stamina = new ReactiveProperty<StaminaValue>(entity.Stamina);
        }

        ///<summary>SAN値</summary>
        public ReadOnlyReactiveProperty<SanValue> San => _san;
        ///<summary>スタミナ</summary>
        public ReadOnlyReactiveProperty<StaminaValue> Stamina => _stamina;

        private readonly ReactiveProperty<SanValue> _san;
        private readonly ReactiveProperty<StaminaValue> _stamina;

        ///<summary>
        ///SAN値を差し替えて通知する
        ///</summary>
        public void SetSan(SanValue san) => _san.Value = san;

        ///<summary>
        ///スタミナを差し替えて通知する
        ///</summary>
        public void SetStamina(StaminaValue stamina) => _stamina.Value = stamina;

        ///<summary>
        ///破棄する
        ///</summary>
        public void Dispose()
        {
            _san.Dispose();
            _stamina.Dispose();
        }
    }
}
