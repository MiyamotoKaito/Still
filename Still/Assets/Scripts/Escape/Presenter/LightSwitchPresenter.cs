using System;
using System.Collections.Generic;
using R3;
using Still.Utility;
using VContainer.Unity;

namespace Still.Escape
{
    ///<summary>
    ///点灯状態をスイッチの見た目へ反映し、調べる入力をControllerへ中継する
    ///</summary>
    public sealed class LightSwitchPresenter : IInitializable, IDisposable
    {
        public LightSwitchPresenter(SceneComponentList<LightSwitch> lightSwitches, LightSwitchModel model, LightSwitchController controller)
        {
            _lightSwitches = lightSwitches.Items;
            _model = model;
            _controller = controller;
        }

        private readonly IReadOnlyList<LightSwitch> _lightSwitches;
        private readonly LightSwitchModel _model;
        private readonly LightSwitchController _controller;
        private readonly List<(LightSwitch LightSwitch, Action Handler)> _handlers = new();
        private readonly CompositeDisposable _disposables = new();

        ///<summary>
        ///購読を始める
        ///</summary>
        public void Initialize()
        {
            // スイッチの番号はSceneComponentListの並び順。Entity側も同じ一覧から作っている
            for (int i = 0; i < _lightSwitches.Count; i++)
            {
                var index = i;
                var view = _lightSwitches[i];

                Action handler = () => _controller.Toggle(index);
                view.OnInteracted += handler;
                _handlers.Add((view, handler));

                _model.IsOn(index).Subscribe(view.SetOn).AddTo(_disposables);
            }
        }

        ///<summary>
        ///購読をやめる
        ///</summary>
        public void Dispose()
        {
            foreach (var (lightSwitch, handler) in _handlers)
            {
                if (lightSwitch != null) lightSwitch.OnInteracted -= handler;
            }
            _handlers.Clear();
            _disposables.Dispose();
        }
    }
}
