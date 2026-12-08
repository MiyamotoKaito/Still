using Still.Common;
using UnityEngine;

namespace Still.Escape
{
    ///<summary>
    ///照明スイッチの切り替え。点灯数をワールドステートへ反映する
    ///</summary>
    public sealed class LightSwitchUsecase : ILightSwitchUsecase
    {
        public LightSwitchUsecase(LightSwitchModel model, IWorldStates worldStates, IAudioService audio)
        {
            _model = model;
            _worldStates = worldStates;
            _audio = audio;
        }

        ///<summary>シーン内のスイッチの数</summary>
        public int Count => _model.Count;

        private readonly LightSwitchModel _model;
        private readonly IWorldStates _worldStates;
        private readonly IAudioService _audio;

        ///<summary>
        ///点灯しているか
        ///</summary>
        public bool IsOn(int index) => _model.IsOn(index).CurrentValue;

        ///<summary>
        ///IDで指定した照明スイッチが点いているか（同じIDが複数あればどれか1つ）
        ///</summary>
        public bool IsOn(string switchId)
        {
            for (int i = 0; i < _model.Count; i++)
            {
                if (_model.GetSpec(i).SwitchId == switchId && IsOn(i)) return true;
            }
            return false;
        }

        ///<summary>
        ///スイッチの場所（ゴーストが向かう目印）
        ///</summary>
        public Transform GetLocation(int index) => _model.GetSpec(index).Location;

        ///<summary>
        ///全スイッチを消灯状態から始める
        ///</summary>
        public void TurnOffAll()
        {
            for (int i = 0; i < _model.Count; i++) _model.SetOn(i, false);
            UpdateLightingCount();
        }

        ///<summary>
        ///スイッチを切り替える
        ///</summary>
        public void Toggle(int index)
        {
            _audio.PlaySe("Light1");
            _model.SetOn(index, !IsOn(index));
            UpdateLightingCount();
        }

        // ±1の足し引きだと初期化や重複呼び出しで実際の点灯数とずれるので、毎回数え直して上書きする
        private void UpdateLightingCount()
        {
            _worldStates.ModifyState(WorldStateType.OnLighting, _model.CountOn());
        }
    }
}
