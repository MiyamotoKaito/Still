using System.Linq;
using Still.Common;
using Still.Utility;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Still.Escape
{
    ///<summary>
    ///脱出要素（ミッション・調べる物・扉・照明・部屋）の登録。InGameスコープで使う
    ///</summary>
    [CreateAssetMenu(fileName = "EscapeInstaller", menuName = "Installer/Escape")]
    public sealed class EscapeInstaller : InstallerObject
    {
        [SerializeField] private MissionConfig _missionConfig;

        ///<summary>
        ///登録する
        ///</summary>
        public override void Install(IContainerBuilder builder)
        {
            builder.RegisterInstance(_missionConfig);

            builder.RegisterComponentInHierarchy<EscapeChecklistView>();
            builder.RegisterComponentInHierarchy<EndingView>();
            builder.RegisterSceneComponents<MissionTargetView>();
            builder.RegisterSceneComponents<DoorView>();
            builder.RegisterSceneComponents<LightSwitch>();
            builder.RegisterSceneComponents<Room>();

            // シーンに並べた物の数と変わらない情報はViewから読み取ってEntityへ渡し、番号はViewの一覧と同じ並びにする
            builder.Register(r => new MissionEntity(r.Resolve<SceneComponentList<MissionTargetView>>().Items
                .Select(view => new MissionTargetSpec(view.Id, view.IsConsumable, view.IsToggle)).ToArray()), Lifetime.Singleton);
            builder.Register(r => new DoorEntity(r.Resolve<SceneComponentList<DoorView>>().Items.Count), Lifetime.Singleton);
            builder.Register(r => new LightSwitchEntity(r.Resolve<SceneComponentList<LightSwitch>>().Items
                .Select(view => new LightSwitchSpec(view.SwitchId, view.transform)).ToArray()), Lifetime.Singleton);
            builder.Register(r => new RoomEntity(r.Resolve<SceneComponentList<Room>>().Items
                .Select(view => view.Door).ToArray()), Lifetime.Singleton);

            builder.Register<MissionModel>(Lifetime.Singleton);
            builder.Register<DoorModel>(Lifetime.Singleton);
            builder.Register<LightSwitchModel>(Lifetime.Singleton);

            builder.Register<MissionUsecase>(Lifetime.Singleton);
            builder.Register<DoorUsecase>(Lifetime.Singleton);
            builder.Register<LightSwitchUsecase>(Lifetime.Singleton).AsSelf().As<ILightSwitchUsecase>();
            builder.Register<RoomUsecase>(Lifetime.Singleton).AsSelf().As<IRoomQuery>();
            builder.Register<LightFlickerService>(Lifetime.Singleton).As<IAmbientLightFlicker>();

            builder.RegisterEntryPoint<MissionController>().AsSelf();
            builder.Register<DoorController>(Lifetime.Singleton);
            builder.RegisterEntryPoint<LightSwitchController>().AsSelf();
            builder.Register<RoomController>(Lifetime.Singleton);
            builder.RegisterEntryPoint<MissionTicker>();

            builder.RegisterEntryPoint<MissionPresenter>();
            builder.RegisterEntryPoint<DoorPresenter>();
            builder.RegisterEntryPoint<RoomPresenter>();
            builder.RegisterEntryPoint<LightSwitchPresenter>();
        }
    }
}
