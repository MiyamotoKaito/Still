namespace Still.Player
{
    ///<summary>
    ///プレイヤーの懐中電灯
    ///</summary>
    public sealed class SpotLightEntity
    {
        ///<summary>点いているか</summary>
        public bool IsOn { get; private set; }

        ///<summary>
        ///点灯／消灯を切り替える
        ///</summary>
        public void Toggle() => IsOn = !IsOn;
    }
}
