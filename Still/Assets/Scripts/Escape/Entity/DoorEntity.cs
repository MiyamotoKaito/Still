namespace Still.Escape
{
    ///<summary>
    ///全ドアの開閉状態。ドアは番号で指定する
    ///</summary>
    public sealed class DoorEntity
    {
        public DoorEntity(int count)
        {
            _isOpen = new bool[count];
        }

        ///<summary>ドアの数</summary>
        public int Count => _isOpen.Length;

        private readonly bool[] _isOpen;

        ///<summary>
        ///開いているか
        ///</summary>
        public bool IsOpen(int index) => _isOpen[index];

        ///<summary>
        ///開閉状態を変える
        ///</summary>
        public void SetOpen(int index, bool isOpen) => _isOpen[index] = isOpen;
    }
}
