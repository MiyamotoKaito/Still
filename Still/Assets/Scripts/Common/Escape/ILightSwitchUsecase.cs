using UnityEngine;

namespace Still.Common
{
    ///<summary>
    ///照明スイッチの操作（プレイヤーとゴーストの両方が使う）。スイッチは番号で指定する
    ///</summary>
    public interface ILightSwitchUsecase
    {
        ///<summary>シーン内のスイッチの数</summary>
        int Count { get; }

        ///<summary>
        ///点灯しているか
        ///</summary>
        bool IsOn(int index);

        ///<summary>
        ///スイッチの場所（ゴーストが向かう目印）
        ///</summary>
        // ゴーストのエージェントは目的地をTransformで追うため、位置ではなく目印のTransformを渡す
        Transform GetLocation(int index);

        ///<summary>
        ///スイッチを切り替える
        ///</summary>
        void Toggle(int index);
    }
}
