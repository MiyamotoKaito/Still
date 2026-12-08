using VContainer.Unity;

namespace Still.Escape
{
    ///<summary>
    ///照明スイッチの操作を受けてUsecaseを呼ぶ
    ///</summary>
    public sealed class LightSwitchController : IInitializable
    {
        public LightSwitchController(LightSwitchUsecase usecase)
        {
            _usecase = usecase;
        }

        private readonly LightSwitchUsecase _usecase;

        ///<summary>
        ///全スイッチを消灯した状態で始める
        ///</summary>
        public void Initialize() => _usecase.TurnOffAll();

        ///<summary>
        ///プレイヤーが調べたスイッチを切り替える
        ///</summary>
        public void Toggle(int index) => _usecase.Toggle(index);
    }
}
