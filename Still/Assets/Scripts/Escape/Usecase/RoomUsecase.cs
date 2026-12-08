using Still.Common;
using UnityEngine;

namespace Still.Escape
{
    ///<summary>
    ///プレイヤーの部屋への出入りを記録し、ワールドステートへ反映する
    ///</summary>
    public sealed class RoomUsecase : IRoomQuery
    {
        public RoomUsecase(RoomModel model, IWorldStates worldStates)
        {
            _model = model;
            _worldStates = worldStates;
        }

        private readonly RoomModel _model;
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
            for (int i = 0; i < _model.Count; i++)
            {
                if (!_model.IsInside(i)) continue;
                door = _model.GetDoor(i);
                return true;
            }
            door = null;
            return false;
        }

        private void SetInside(int index, bool isInside)
        {
            _model.SetInside(index, isInside);
            // 部屋の境目で出入りが前後しても、どこかの部屋にいる間は1のままにする
            _worldStates.ModifyState(WorldStateType.InTheRoom, _model.IsInAnyRoom() ? 1 : 0);
        }
    }
}
