using System;
using System.Collections.Generic;
using Still.Utility;
using VContainer.Unity;

namespace Still.Escape
{
    ///<summary>
    ///部屋のトリガーの出入りをControllerへ中継する
    ///</summary>
    public sealed class RoomPresenter : IInitializable, IDisposable
    {
        public RoomPresenter(SceneComponentList<Room> rooms, RoomController controller)
        {
            _rooms = rooms.Items;
            _controller = controller;
        }

        private readonly IReadOnlyList<Room> _rooms;
        private readonly RoomController _controller;
        private readonly List<(Room Room, Action Entered, Action Exited)> _handlers = new();

        ///<summary>
        ///購読を始める
        ///</summary>
        public void Initialize()
        {
            // 部屋の番号はSceneComponentListの並び順。Entity側も同じ一覧から作っている
            for (int i = 0; i < _rooms.Count; i++)
            {
                var index = i;
                Action entered = () => _controller.Enter(index);
                Action exited = () => _controller.Exit(index);
                _rooms[i].OnPlayerEntered += entered;
                _rooms[i].OnPlayerExited += exited;
                _handlers.Add((_rooms[i], entered, exited));
            }
        }

        ///<summary>
        ///購読をやめる
        ///</summary>
        public void Dispose()
        {
            foreach (var (room, entered, exited) in _handlers)
            {
                if (room == null) continue;
                room.OnPlayerEntered -= entered;
                room.OnPlayerExited -= exited;
            }
            _handlers.Clear();
        }
    }
}
