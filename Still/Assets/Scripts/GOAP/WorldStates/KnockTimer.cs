using Still.Common;
using UnityEngine;
using VContainer.Unity;

namespace Still.Goap
{
    ///<summary>
    ///プレイヤーが部屋に居続けたらノックできる状態にする（1回の滞在につき1回）
    ///</summary>
    public sealed class KnockTimer : ITickable
    {
        public KnockTimer(IWorldStates worldStates, GhostConfig config)
        {
            _worldStates = worldStates;
            _config = config;
        }

        private float _timeInTheRoom;
        private bool _hasKnocked;

        private readonly IWorldStates _worldStates;
        private readonly GhostConfig _config;

        ///<summary>
        ///滞在時間を数える
        ///</summary>
        public void Tick()
        {
            // 部屋を出たら数え直す（以前は出入りしても加算が続いていた）
            if (_worldStates.GetStateValue(WorldStateType.InTheRoom) != 1)
            {
                _timeInTheRoom = 0f;
                _hasKnocked = false;
                return;
            }

            if (_hasKnocked) return;

            _timeInTheRoom += Time.deltaTime;
            if (_timeInTheRoom < _config.KnockAfterSeconds) return;

            // InTheRoomは「部屋にいる」という事実なので書き換えない。
            // 以前は0に戻していたため、部屋にいるのにCatch2（InTheRoom=0が条件）が動き出していた
            _hasKnocked = true;
            _worldStates.ModifyState(WorldStateType.Knock, 1);
        }
    }
}
