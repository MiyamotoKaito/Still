using System;
using R3;

namespace Still.Escape
{
    ///<summary>
    ///ドアの開閉状態の変化を通知する
    ///</summary>
    public sealed class DoorModel : IDisposable
    {
        public DoorModel(DoorEntity entity)
        {
            _isOpen = new ReactiveProperty<bool>[entity.Count];
            for (int i = 0; i < _isOpen.Length; i++) _isOpen[i] = new ReactiveProperty<bool>(entity.IsOpen(i));
        }

        private readonly ReactiveProperty<bool>[] _isOpen;

        ///<summary>
        ///開いているか
        ///</summary>
        public ReadOnlyReactiveProperty<bool> IsOpen(int index) => _isOpen[index];

        ///<summary>
        ///開閉状態を差し替えて通知する
        ///</summary>
        public void SetOpen(int index, bool isOpen) => _isOpen[index].Value = isOpen;

        ///<summary>
        ///破棄する
        ///</summary>
        public void Dispose()
        {
            foreach (var isOpen in _isOpen) isOpen.Dispose();
        }
    }
}
