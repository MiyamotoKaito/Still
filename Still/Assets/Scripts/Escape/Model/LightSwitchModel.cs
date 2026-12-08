using System;
using System.Collections.Generic;
using R3;
using UnityEngine;

namespace Still.Escape
{
    ///<summary>
    ///照明スイッチ1つ分の、ゲーム中に変わらない情報
    ///</summary>
    public sealed class LightSwitchSpec
    {
        public LightSwitchSpec(string switchId, Transform location)
        {
            SwitchId = switchId;
            Location = location;
        }

        ///<summary>ミッションから指定するID（未設定なら空）</summary>
        public string SwitchId { get; }
        ///<summary>スイッチの場所（ゴーストが向かう目印）</summary>
        // ゴーストのエージェントは目的地をTransformで追うため、UnityEngineの型を例外として持つ
        public Transform Location { get; }
    }

    ///<summary>
    ///全照明スイッチの点灯状態。スイッチは番号で指定する
    ///</summary>
    public sealed class LightSwitchModel : IDisposable
    {
        public LightSwitchModel(IReadOnlyList<LightSwitchSpec> specs)
        {
            _specs = specs;
            _isOn = new ReactiveProperty<bool>[specs.Count];
            for (int i = 0; i < _isOn.Length; i++) _isOn[i] = new ReactiveProperty<bool>(false);
        }

        ///<summary>スイッチの数</summary>
        public int Count => _specs.Count;

        private readonly IReadOnlyList<LightSwitchSpec> _specs;
        private readonly ReactiveProperty<bool>[] _isOn;

        ///<summary>
        ///点灯しているか
        ///</summary>
        public ReadOnlyReactiveProperty<bool> IsOn(int index) => _isOn[index];

        ///<summary>
        ///スイッチの変わらない情報
        ///</summary>
        public LightSwitchSpec GetSpec(int index) => _specs[index];

        ///<summary>
        ///点いているスイッチの数
        ///</summary>
        public int CountOn()
        {
            var count = 0;
            foreach (var isOn in _isOn)
            {
                if (isOn.CurrentValue) count++;
            }
            return count;
        }

        ///<summary>
        ///破棄する
        ///</summary>
        public void Dispose()
        {
            foreach (var isOn in _isOn) isOn.Dispose();
        }

        ///<summary>
        ///点灯状態を変える（Usecaseからだけ呼ぶ）
        ///</summary>
        internal void SetOn(int index, bool isOn) => _isOn[index].Value = isOn;
    }
}
