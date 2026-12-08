using Still.Common;

namespace Still.Escape
{
    ///<summary>
    ///普通のドア（鍵の掛からないドア）の操作を受けてUsecaseを呼ぶ
    ///</summary>
    public sealed class DoorController
    {
        public DoorController(DoorUsecase usecase, IAudioService audio)
        {
            _usecase = usecase;
            _audio = audio;
        }

        private readonly DoorUsecase _usecase;
        private readonly IAudioService _audio;

        ///<summary>
        ///ドアを開け閉めする
        ///</summary>
        public void Toggle(int index)
        {
            _usecase.Toggle(index);
            _audio.PlaySe("DoorOpen");
        }
    }
}
