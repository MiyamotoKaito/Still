namespace Still.Escape
{
    ///<summary>
    ///ドアを開け閉めする
    ///</summary>
    public sealed class DoorUsecase
    {
        public DoorUsecase(DoorModel model)
        {
            _model = model;
        }

        private readonly DoorModel _model;

        ///<summary>
        ///開閉を切り替える
        ///</summary>
        public void Toggle(int index) => _model.SetOpen(index, !_model.IsOpen(index).CurrentValue);
    }
}
