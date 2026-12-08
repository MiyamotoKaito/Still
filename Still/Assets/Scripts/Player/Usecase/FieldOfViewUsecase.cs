namespace Still.Player
{
    ///<summary>
    ///視野角を変える
    ///</summary>
    public sealed class FieldOfViewUsecase
    {
        public FieldOfViewUsecase(FieldOfViewModel model)
        {
            _model = model;
        }

        ///<summary>通常時の視野角</summary>
        public float DefaultFov => _model.DefaultFov;
        ///<summary>現在の視野角</summary>
        public float Fov => _model.Fov.CurrentValue;

        private readonly FieldOfViewModel _model;

        ///<summary>
        ///視野角を変える
        ///</summary>
        public void SetFov(float fov) => _model.SetFov(fov);
    }
}
