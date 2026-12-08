using System;
using R3;

namespace Still.Escape
{
    ///<summary>
    ///全ドアの開閉状態。ドアは番号で指定する
    ///</summary>
    public sealed class DoorModel : IDisposable
    {
        public DoorModel(int count)
        {
            _isOpen = new ReactiveProperty<bool>[count];
            for (int i = 0; i < _isOpen.Length; i++) _isOpen[i] = new ReactiveProperty<bool>(false);
        }

        ///<summary>ドアの数</summary>
        public int Count => _isOpen.Length;

        private readonly ReactiveProperty<bool>[] _isOpen;

        ///<summary>
        ///開いているか
        ///</summary>
        public ReadOnlyReactiveProperty<bool> IsOpen(int index) => _isOpen[index];

        ///<summary>
        ///破棄する
        ///</summary>
        public void Dispose()
        {
            foreach (var isOpen in _isOpen) isOpen.Dispose();
        }

        ///<summary>
        ///開閉状態を変える（Usecaseからだけ呼ぶ）
        ///</summary>
        internal void SetOpen(int index, bool isOpen) => _isOpen[index].Value = isOpen;
    }
}
