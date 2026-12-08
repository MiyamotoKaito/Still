using Still.Common;

namespace Still.Player
{
    ///<summary>
    ///SAN値とスタミナのルール
    ///</summary>
    public sealed class PlayerStatusUsecase : ISanUsecase
    {
        public PlayerStatusUsecase(PlayerStatusModel model, PlayerConfig config)
        {
            _model = model;
            _config = config;
        }

        ///<summary>SAN値が尽きてゲームオーバーになるか</summary>
        public bool IsDepleted => _model.San.CurrentValue.IsDepleted;
        ///<summary>ダッシュできるか</summary>
        public bool CanDash => !_model.Stamina.CurrentValue.IsEmpty;
        ///<summary>スタミナ回復の倍率（恐怖で息が上がると下がる）</summary>
        public float RecoveryMultiplier { get; set; } = 1f;

        private readonly PlayerStatusModel _model;
        private readonly PlayerConfig _config;

        ///<summary>
        ///SAN値を減らす
        ///</summary>
        public void Damage(float amount)
        {
            _model.SetSan(_model.San.CurrentValue.Add(-amount));
        }

        ///<summary>
        ///経過時間分のスタミナ消費／回復とSAN値の消耗を反映する
        ///</summary>
        public void Tick(bool isDashing, float deltaTime)
        {
            var stamina = _model.Stamina.CurrentValue;
            // スタミナが尽きてもダッシュボタンを押している間は回復させない
            if (isDashing)
            {
                _model.SetStamina(stamina.Add(-_config.DashStaminaCost * deltaTime));
                // 走り回るほど正気を失う
                Damage(_config.DashSanCost * deltaTime);
                return;
            }

            if (!stamina.IsFull) _model.SetStamina(stamina.Add(_config.StaminaRecovery * RecoveryMultiplier * deltaTime));
        }
    }
}
