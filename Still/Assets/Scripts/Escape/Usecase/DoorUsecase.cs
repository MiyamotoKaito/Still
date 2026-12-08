namespace Still.Escape
{
    ///<summary>
    ///ドアを開け閉めする
    ///</summary>
    public sealed class DoorUsecase
    {
        public DoorUsecase(DoorEntity entity, DoorModel model)
        {
            _entity = entity;
            _model = model;
        }

        private readonly DoorEntity _entity;
        private readonly DoorModel _model;

        ///<summary>
        ///開閉を切り替える
        ///</summary>
        public void Toggle(int index)
        {
            _entity.SetOpen(index, !_entity.IsOpen(index));
            _model.SetOpen(index, _entity.IsOpen(index));
        }
    }
}
