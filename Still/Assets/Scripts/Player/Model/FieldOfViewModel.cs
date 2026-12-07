using System;
using R3;

namespace Still.Player
{
    ///<summary>
    ///視野角の変化を通知する
    ///</summary>
    public sealed class FieldOfViewModel : IDisposable
    {
        public FieldOfViewModel(FieldOfViewEntity entity)
        {
            _fov = new ReactiveProperty<float>(entity.Fov);
        }

        ///<summary>現在の視野角</summary>
        public ReadOnlyReactiveProperty<float> Fov => _fov;

        private readonly ReactiveProperty<float> _fov;

        ///<summary>
        ///視野角を差し替えて通知する
        ///</summary>
        public void SetFov(float fov) => _fov.Value = fov;

        ///<summary>
        ///破棄する
        ///</summary>
        public void Dispose() => _fov.Dispose();
    }
}
