using UnityEngine;

namespace Still.Common
{
    ///<summary>
    ///プレイヤーから見たゴースト（視線判定用）。このコンポーネントの付いたコライダーをゴーストとみなす
    ///</summary>
    public interface IGhost
    {
        ///<summary>プレイヤーが視線を向ける先（体の中心）</summary>
        Vector3 SightPoint { get; }
    }
}
