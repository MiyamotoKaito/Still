namespace Still.Common
{
    ///<summary>
    ///GOAPのワールドステートのキー
    ///</summary>
    // アセットには数値で保存されるので、並びを変えたり途中に追加したりしない
    public enum WorldStateType
    {
        // プレイヤー関連
        PlayerVisible,
        NearbyPlayer,

        // エネミー自身の状態
        IsCatch,
        IsChasing,
        LookAround,
        EnemyPatrol,

        // ターゲットとコンテキスト
        HasTarget,
        Arrived,
        IsAtLightSwitch,

        // オブジェクト・環境の状態
        OnLighting,
        TurnOffLight,
        OnLightSwitchIsBroken,
        HeardSound,

        // イベント
        EventCount,
        InTheRoom,
        FearLevel,
        Knock,

        GhostDetected,
        FocusMe,
        Teleport,

        // ゴーストがプレイヤーに気づいた（見つめ終えた）
        Noticed,

        // ミッションの儀式（蓄音機を鳴らし続ける）が進行中
        RitualActive,

        // プレイヤーがゴーストと違う階にいる（階どうしはNavMeshでつながらず、追っても届かない）
        PlayerOnOtherFloor,
    }
}
