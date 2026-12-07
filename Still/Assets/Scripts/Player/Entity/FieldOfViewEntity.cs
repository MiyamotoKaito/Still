namespace Still.Player
{
    ///<summary>
    ///プレイヤーカメラの視野角
    ///</summary>
    public sealed class FieldOfViewEntity
    {
        public FieldOfViewEntity(PlayerConfig config)
        {
            DefaultFov = config.DefaultFOV;
            Fov = config.DefaultFOV;
        }

        ///<summary>通常時の視野角</summary>
        public float DefaultFov { get; }
        ///<summary>現在の視野角</summary>
        public float Fov { get; private set; }

        ///<summary>
        ///視野角を変える
        ///</summary>
        public void SetFov(float fov) => Fov = fov;
    }
}
