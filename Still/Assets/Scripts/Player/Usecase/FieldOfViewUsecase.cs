namespace Still.Player
{
    ///<summary>
    ///視野角を変え、表示用のModelへ反映する
    ///</summary>
    public sealed class FieldOfViewUsecase
    {
        public FieldOfViewUsecase(FieldOfViewEntity entity, FieldOfViewModel model)
        {
            _entity = entity;
            _model = model;
        }

        ///<summary>通常時の視野角</summary>
        public float DefaultFov => _entity.DefaultFov;
        ///<summary>現在の視野角</summary>
        public float Fov => _entity.Fov;

        private readonly FieldOfViewEntity _entity;
        private readonly FieldOfViewModel _model;

        ///<summary>
        ///視野角を変える
        ///</summary>
        public void SetFov(float fov)
        {
            _entity.SetFov(fov);
            _model.SetFov(_entity.Fov);
        }
    }
}
