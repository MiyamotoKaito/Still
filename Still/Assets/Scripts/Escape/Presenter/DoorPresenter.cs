using System;
using System.Collections.Generic;
using R3;
using Still.Utility;
using VContainer.Unity;

namespace Still.Escape
{
    ///<summary>
    ///開閉状態をドアの見た目へ反映し、普通のドアを調べる入力をControllerへ中継する
    ///</summary>
    public sealed class DoorPresenter : IInitializable, IDisposable
    {
        public DoorPresenter(SceneComponentList<DoorView> doors, DoorModel model, DoorController controller)
        {
            _doors = doors.Items;
            _model = model;
            _controller = controller;
        }

        private readonly IReadOnlyList<DoorView> _doors;
        private readonly DoorModel _model;
        private readonly DoorController _controller;
        private readonly List<(DoorView Door, Action Handler)> _handlers = new();
        private readonly CompositeDisposable _disposables = new();

        ///<summary>
        ///購読を始める
        ///</summary>
        public void Initialize()
        {
            // ドアの番号はSceneComponentListの並び順（鍵付きドアも含む）。Entity側も同じ一覧から作っている
            for (int i = 0; i < _doors.Count; i++)
            {
                var index = i;
                var door = _doors[i];
                _model.IsOpen(index).Subscribe(door.SetOpen).AddTo(_disposables);

                // 鍵付きドアは解錠の判定があるのでMissionPresenterが入力を扱う
                if (door is LockedDoor) continue;

                Action handler = () => _controller.Toggle(index);
                door.OnInteracted += handler;
                _handlers.Add((door, handler));
            }
        }

        ///<summary>
        ///購読をやめる
        ///</summary>
        public void Dispose()
        {
            foreach (var (door, handler) in _handlers)
            {
                if (door != null) door.OnInteracted -= handler;
            }
            _handlers.Clear();
            _disposables.Dispose();
        }
    }
}
