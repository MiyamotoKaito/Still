using System.Collections.Generic;
using System.Linq;
using Still.Common;
using UnityEngine;

namespace Still.Escape
{
    ///<summary>
    ///ミッションのルール（ステージの進行・目標の判定・効果の実行・チェックポイント）
    ///</summary>
    // 暗転・エンディング・階移動・モード遷移のような命令はMissionControllerが持つ
    public sealed class MissionUsecase : IMissionEffectContext, IMissionContext
    {
        public MissionUsecase(MissionConfig config, MissionEntity entity, MissionModel model, LightSwitchUsecase lightSwitches,
                              IWorldStates worldStates, IAudioService audio, ISanUsecase san, ICheckpoint checkpoint)
        {
            _config = config;
            _entity = entity;
            _model = model;
            _lightSwitches = lightSwitches;
            _worldStates = worldStates;
            _audio = audio;
            _san = san;
            _checkpoint = checkpoint;
        }

        ///<summary>全ステージを終えたか</summary>
        public bool IsCleared => _entity.StageIndex >= _config.Stages.Count;
        ///<summary>いまのステージの目標の進み具合</summary>
        public IReadOnlyList<IObjectiveTracker> Trackers => _entity.Trackers;
        ///<summary>いまのステージの見出し（全ステージ達成後はクリア後の文）</summary>
        public string CurrentTitle => IsCleared ? _config.ClearMessage : _config.Stages[_entity.StageIndex].Title;

        private readonly MissionConfig _config;
        private readonly MissionEntity _entity;
        private readonly MissionModel _model;
        private readonly LightSwitchUsecase _lightSwitches;
        private readonly IWorldStates _worldStates;
        private readonly IAudioService _audio;
        private readonly ISanUsecase _san;
        private readonly ICheckpoint _checkpoint;

        ///<summary>
        ///最初のステージから始める
        ///</summary>
        public void Begin()
        {
            EnterStage(0);
        }

        ///<summary>
        ///調べる物を調べる。目標の判定をして、使えるなら使った状態にする
        ///</summary>
        public InteractOutcomeType InteractTarget(int index)
        {
            var target = _entity.GetTarget(index);
            if (target.IsConsumable && _entity.IsUsed(index)) return InteractOutcomeType.Ignored;

            var outcome = HandleInteract(target.Id);
            // 拾う物などは、いまの目標に関係ないときは使わずに残しておく
            if (target.IsConsumable && outcome != InteractOutcomeType.Progressed) return outcome;

            _entity.UseTarget(index);
            _model.NotifyTargetUsed(index);
            return outcome;
        }

        ///<summary>
        ///調べる物が使用中か（切り替え式なら現在の状態）
        ///</summary>
        public bool IsTargetActive(int index) => _entity.IsActive(index);

        ///<summary>
        ///時間で進む目標（儀式）を更新する
        ///</summary>
        public void Tick(float deltaTime)
        {
            if (IsCleared) return;

            bool changed = false;
            foreach (var tracker in _entity.Trackers) changed |= tracker.Tick(deltaTime, this);
            UpdateRitualState();

            if (!changed) return;
            _model.NotifyProgressChanged();
            CompleteStageIfDone();
        }

        ///<summary>
        ///捕まったときに戻る位置を保存する
        ///</summary>
        public void SaveCheckpoint(Vector3 position) => _checkpoint.Save(position);

        ///<summary>
        ///ドアを開けられるか
        ///</summary>
        public bool IsDoorUnlocked(TargetId door) => _entity.IsDoorUnlocked(door);

        ///<summary>
        ///開けると脱出になるドアか
        ///</summary>
        public bool IsExit(TargetId door) => door.Value == _config.ExitDoorId;

        ///<summary>
        ///ドアを開けられるようにする
        ///</summary>
        public void UnlockDoor(TargetId door)
        {
            if (_entity.UnlockDoor(door)) _model.NotifyDoorUnlocked(door);
        }

        ///<summary>
        ///隠れていた調べる物を出現させる
        ///</summary>
        public void RevealTarget(TargetId target) => _model.NotifyTargetRevealed(target);

        ///<summary>
        ///ワールドステートを書き換える
        ///</summary>
        public void SetWorldState(WorldStateType key, int value) => _worldStates.ModifyState(key, value);

        ///<summary>
        ///SEを鳴らす
        ///</summary>
        public void PlaySe(string soundName) => _audio.PlaySe(soundName);

        ///<summary>
        ///切り替え式の物が動いているか
        ///</summary>
        public bool IsTargetActive(TargetId target) => _entity.IsToggleTargetActive(target);

        ///<summary>
        ///指定した照明スイッチが点いているか
        ///</summary>
        public bool IsLightOn(TargetId lightSwitch) => _lightSwitches.IsOn(lightSwitch.Value);

        // 調べたことをいまのステージの目標へ渡す。間違えたらペナルティを与える
        private InteractOutcomeType HandleInteract(TargetId target)
        {
            if (IsCleared) return InteractOutcomeType.Ignored;

            var result = InteractOutcomeType.Ignored;
            foreach (var tracker in _entity.Trackers)
            {
                var outcome = tracker.HandleInteract(target);
                if (outcome.OutcomeType == InteractOutcomeType.Ignored) continue;

                if (outcome.OutcomeType == InteractOutcomeType.Mistake)
                {
                    _san.Damage(outcome.SanDamage);
                    if (!string.IsNullOrEmpty(outcome.MistakeSe)) _audio.PlaySe(outcome.MistakeSe);
                }
                // 同じ物が複数の目標に関わる場合は「進んだ」を優先して返す
                if (result != InteractOutcomeType.Progressed) result = outcome.OutcomeType;
            }

            if (result == InteractOutcomeType.Ignored) return result;

            _model.NotifyProgressChanged();
            CompleteStageIfDone();
            return result;
        }

        private void SetStage(int stageIndex, IReadOnlyList<IObjectiveTracker> trackers)
        {
            _entity.SetStage(stageIndex, trackers);
            _model.SetStageIndex(_entity.StageIndex);
            _model.NotifyProgressChanged();
        }

        private void EnterStage(int stageIndex)
        {
            if (stageIndex >= _config.Stages.Count)
            {
                SetStage(stageIndex, System.Array.Empty<IObjectiveTracker>());
                UpdateRitualState();
                return;
            }

            var stage = _config.Stages[stageIndex];
            SetStage(stageIndex, stage.Objectives.Select(objective => objective.CreateTracker()).ToArray());
            foreach (var effect in stage.OnStart) effect.Apply(this);
            // 目標の無いステージ（演出だけのステージ）はすぐ次へ進む
            CompleteStageIfDone();
        }

        private void CompleteStageIfDone()
        {
            if (IsCleared || !_entity.Trackers.All(tracker => tracker.IsCompleted)) return;

            var stageIndex = _entity.StageIndex;
            foreach (var effect in _config.Stages[stageIndex].OnComplete) effect.Apply(this);
            EnterStage(stageIndex + 1);
        }

        // 儀式が進行中の間だけ RitualActive を立て、ゴーストに照明を消しに来させる
        private void UpdateRitualState()
        {
            // 毎フレーム呼ばれるので、LINQ（列挙子とラムダの確保）を使わずに調べる
            bool isRunning = false;
            foreach (var tracker in _entity.Trackers)
            {
                if (tracker is not RitualTracker { IsRunning: true }) continue;
                isRunning = true;
                break;
            }
            _worldStates.ModifyState(WorldStateType.RitualActive, isRunning ? 1 : 0);
        }
    }
}
