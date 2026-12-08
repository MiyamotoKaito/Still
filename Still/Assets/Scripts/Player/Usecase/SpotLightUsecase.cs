namespace Still.Player
{
    ///<summary>
    ///懐中電灯を切り替える
    ///</summary>
    public sealed class SpotLightUsecase
    {
        public SpotLightUsecase(SpotLightModel model)
        {
            _model = model;
        }

        ///<summary>点いているか</summary>
        public bool IsOn => _model.IsOn.CurrentValue;

        private readonly SpotLightModel _model;

        ///<summary>
        ///点灯／消灯を切り替える
        ///</summary>
        public void Toggle() => _model.SetIsOn(!IsOn);
    }
}
