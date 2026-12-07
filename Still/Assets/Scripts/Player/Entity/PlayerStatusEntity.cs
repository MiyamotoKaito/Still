namespace Still.Player
{
    ///<summary>
    ///プレイヤーのSAN値とスタミナ
    ///</summary>
    public sealed class PlayerStatusEntity
    {
        public PlayerStatusEntity(PlayerConfig config)
        {
            San = new SanValue(config.DefaultSANValue, config.DefaultSANValue);
            Stamina = new StaminaValue(config.DefaultStaminaValue, config.DefaultStaminaValue);
        }

        ///<summary>SAN値</summary>
        public SanValue San { get; private set; }
        ///<summary>スタミナ</summary>
        public StaminaValue Stamina { get; private set; }

        ///<summary>
        ///SAN値を差し替える
        ///</summary>
        public void SetSan(SanValue san) => San = san;

        ///<summary>
        ///スタミナを差し替える
        ///</summary>
        public void SetStamina(StaminaValue stamina) => Stamina = stamina;
    }
}
