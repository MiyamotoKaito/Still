namespace Still.Player
{
    ///<summary>
    ///懐中電灯を切り替え、表示用のModelへ反映する
    ///</summary>
    public sealed class SpotLightUsecase
    {
        public SpotLightUsecase(SpotLightEntity entity, SpotLightModel model)
        {
            _entity = entity;
            _model = model;
        }

        ///<summary>点いているか</summary>
        public bool IsOn => _entity.IsOn;

        private readonly SpotLightEntity _entity;
        private readonly SpotLightModel _model;

        ///<summary>
        ///点灯／消灯を切り替える
        ///</summary>
        public void Toggle()
        {
            _entity.Toggle();
            _model.SetIsOn(_entity.IsOn);
        }
    }
}
