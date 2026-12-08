using Still.Common;
using UnityEngine;

namespace Still.Escape
{
    ///<summary>
    ///プレイヤーの部屋への出入りを記録し、ワールドステートへ反映する
    ///</summary>
    public sealed class RoomUsecase : IRoomQuery
    {
        public RoomUsecase(RoomEntity entity, IWorldStates worldStates)
        {
            _entity = entity;
            _worldStates = worldStates;
        }

        private readonly RoomEntity _entity;
        private readonly IWorldStates _worldStates;

        ///<summary>
        ///部屋に入った
        ///</summary>
        public void Enter(int index) => SetInside(index, true);

        ///<summary>
        ///部屋を出た
        ///</summary>
        public void Exit(int index) => SetInside(index, false);

        ///<summary>
        ///プレイヤーがいる部屋のドアを取得する
        ///</summary>
        public bool TryGetOccupiedRoomDoor(out Transform door)
        {
            for (int i = 0; i < _entity.Count; i++)
            {
                if (!_entity.IsInside(i)) continue;
                door = _entity.GetDoor(i);
                return true;
            }
            door = null;
            return false;
        }

        private void SetInside(int index, bool isInside)
        {
            _entity.SetInside(index, isInside);
            // 部屋の境目で出入りが前後しても、どこかの部屋にいる間は1のままにする
            _worldStates.ModifyState(WorldStateType.InTheRoom, _entity.IsInAnyRoom() ? 1 : 0);
        }
    }
}
