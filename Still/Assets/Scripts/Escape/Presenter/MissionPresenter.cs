using System;
using System.Collections.Generic;
using System.Linq;
using R3;
using Still.Common;
using Still.Utility;
using VContainer;
using VContainer.Unity;

namespace Still.Escape
{
    ///<summary>
    ///ミッションの進み具合を画面へ反映し、調べる物と鍵付きドアの入力をControllerへ中継する
    ///</summary>
    public sealed class MissionPresenter : IInitializable, IDisposable
    {
        private const string MissionPopupFormat = "New Mission: {0}";

        public MissionPresenter(MissionModel model, MissionUsecase usecase, MissionController controller,
                                SceneComponentList<MissionTargetView> targets, SceneComponentList<DoorView> doors,
                                EscapeChecklistView checklist, IAudioService audio, IObjectResolver resolver)
        {
            _model = model;
            _usecase = usecase;
            _controller = controller;
            _targets = targets.Items;
            _doors = doors.Items;
            _checklist = checklist;
            _audio = audio;
            _resolver = resolver;
        }

        private readonly MissionModel _model;
        private readonly MissionUsecase _usecase;
        private readonly MissionController _controller;
        private readonly IReadOnlyList<MissionTargetView> _targets;
        private readonly IReadOnlyList<DoorView> _doors;
        private readonly EscapeChecklistView _checklist;
        private readonly IAudioService _audio;
        private readonly IObjectResolver _resolver;
        private readonly List<(MissionTargetView Target, Action Handler)> _targetHandlers = new();
        private readonly List<(LockedDoor Door, Action Handler)> _doorHandlers = new();
        private readonly CompositeDisposable _disposables = new();

        ///<summary>
        ///入力と状態の購読を始める
        ///</summary>
        public void Initialize()
        {
            // 調べる物とドアの番号はSceneComponentListの並び順。Model側も同じ一覧から作っている
            for (int i = 0; i < _targets.Count; i++)
            {
                var index = i;
                var target = _targets[i];
                // 演出はSerializeReferenceの値なのでコンテナが生成できず、ここで注入する
                if (target.UseEvent != null) _resolver.Inject(target.UseEvent);
                target.ResetState();

                Action handler = () => _controller.InteractTarget(index);
                target.OnInteracted += handler;
                _targetHandlers.Add((target, handler));
            }

            for (int i = 0; i < _doors.Count; i++)
            {
                if (_doors[i] is not LockedDoor door) continue;

                var index = i;
                Action handler = () => _controller.InteractLockedDoor(index, door.Id, door.WarpDestination);
                door.OnInteracted += handler;
                _doorHandlers.Add((door, handler));
                door.SetLocked(!_usecase.IsDoorUnlocked(door.Id));
            }

            _model.OnProgressChanged.Subscribe(_ => RefreshChecklist()).AddTo(_disposables);
            // 始まる前（-1）は見出しが無いので飛ばし、最初のステージに入った時点から知らせる
            _model.StageIndex
                .Where(index => index >= 0)
                .Subscribe(_ => _checklist.ShowPopup(string.Format(MissionPopupFormat, _usecase.CurrentTitle)))
                .AddTo(_disposables);
            _model.OnDoorUnlocked.Subscribe(UnlockDoorViews).AddTo(_disposables);
            _model.OnTargetRevealed.Subscribe(RevealTargetViews).AddTo(_disposables);
            _model.OnTargetUsed.Subscribe(ShowTargetUsed).AddTo(_disposables);
        }

        ///<summary>
        ///購読をやめる
        ///</summary>
        public void Dispose()
        {
            foreach (var (target, handler) in _targetHandlers)
            {
                if (target != null) target.OnInteracted -= handler;
            }
            foreach (var (door, handler) in _doorHandlers)
            {
                if (door != null) door.OnInteracted -= handler;
            }
            _targetHandlers.Clear();
            _doorHandlers.Clear();
            _disposables.Dispose();
        }

        private void ShowTargetUsed(int index)
        {
            var target = _targets[index];
            bool isActive = _usecase.IsTargetActive(index);
            target.ShowUsed(isActive);

            if (!string.IsNullOrEmpty(target.UseSe))
            {
                if (target.AudioSource != null) _audio.PlaySe(target.UseSe, target.AudioSource);
                else _audio.PlaySe(target.UseSe);
            }

            if (!string.IsNullOrEmpty(target.UseBgm) && target.AudioSource != null)
            {
                if (isActive) _audio.PlayBgm(target.UseBgm, target.AudioSource);
                else _audio.Stop(target.AudioSource);
            }

            if (isActive) target.UseEvent?.Play();
        }

        private void UnlockDoorViews(TargetId id)
        {
            string message = null;
            foreach (var view in _doors)
            {
                if (view is not LockedDoor door || door.Id != id) continue;
                door.SetLocked(false);
                // 階段のように同じIDのドアが両方の階にあっても、お知らせは1回だけ出す
                if (string.IsNullOrEmpty(message)) message = door.UnlockedMessage;
            }
            if (!string.IsNullOrEmpty(message)) _checklist.ShowPopup(message);
        }

        private void RevealTargetViews(TargetId id)
        {
            foreach (var target in _targets.Where(t => t.Id == id)) target.Reveal();
        }

        private void RefreshChecklist()
        {
            _checklist.Show(_usecase.CurrentTitle, _usecase.Trackers.Select(tracker => tracker.Describe()).ToArray());
        }
    }
}
