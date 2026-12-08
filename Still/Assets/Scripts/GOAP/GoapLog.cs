using System.Diagnostics;

namespace Still.Goap
{
    ///<summary>
    ///GOAPの動きを追うための開発用ログ
    ///</summary>
    // Debug.Logはスタックトレースを取るので重く、ワールドステートが変わるたびに呼ぶとビルド後も負荷が残る。
    // Conditionalにしておくと、呼び出しごと（引数の文字列の組み立ても含めて）エディタ以外では消える
    public static class GoapLog
    {
        ///<summary>
        ///エディタで実行しているときだけログを出す
        ///</summary>
        [Conditional("UNITY_EDITOR")]
        public static void Log(string message) => UnityEngine.Debug.Log(message);
    }
}
