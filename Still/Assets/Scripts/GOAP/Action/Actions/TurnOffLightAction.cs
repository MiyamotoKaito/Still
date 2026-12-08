using System;
using Still.Common;
using VContainer;

namespace Still.Goap
{
    ///<summary>
    ///ターゲットの照明スイッチを消す
    ///</summary>
    [Serializable]
    public class TurnOffLightAction : ActionBase
    {
        private ILightSwitchUsecase _lightSwitches;
        private int _targetIndex = -1;

        ///<summary>
        ///依存を受け取る
        ///</summary>
        [Inject]
        public void InjectDependencies(ILightSwitchUsecase lightSwitches)
        {
            _lightSwitches = lightSwitches;
        }

        ///<summary>
        ///点いていれば消して完了
        ///</summary>
        public override bool Perform(IAgentController agent)
        {
            if (_targetIndex >= 0 && _lightSwitches.IsOn(_targetIndex)) _lightSwitches.Toggle(_targetIndex);
            return true;
        }

        ///<summary>
        ///ターゲットの目印に対応するスイッチを探す
        ///</summary>
        public override void SetTarget(IAgentController agent)
        {
            _targetIndex = -1;
            for (int i = 0; i < _lightSwitches.Count; i++)
            {
                if (_lightSwitches.GetLocation(i) != agent.CurrentTarget) continue;
                _targetIndex = i;
                return;
            }
        }
    }
}
