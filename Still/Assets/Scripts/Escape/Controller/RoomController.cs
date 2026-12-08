namespace Still.Escape
{
    ///<summary>
    ///部屋の出入りを受けてUsecaseを呼ぶ
    ///</summary>
    public sealed class RoomController
    {
        public RoomController(RoomUsecase usecase)
        {
            _usecase = usecase;
        }

        private readonly RoomUsecase _usecase;

        ///<summary>
        ///プレイヤーが部屋に入った
        ///</summary>
        public void Enter(int index) => _usecase.Enter(index);

        ///<summary>
        ///プレイヤーが部屋を出た
        ///</summary>
        public void Exit(int index) => _usecase.Exit(index);
    }
}
