using UnityEngine;
using Zenject;

namespace CodeBase.Infrastructure.DI
{
    public class LocationInstaller : MonoInstaller
    {
        public Transform Startpoint;
        public GameObject PrefabReference;

        public override void InstallBindings()
        {
           // BindHero();
        }

        private void BindHero()
        {
            Transform herotransform = Container
                            .InstantiatePrefabForComponent<Transform>(PrefabReference, Startpoint.position, Quaternion.identity, null);

            Container
                .Bind<Transform>()
                .FromInstance(herotransform)
                .AsSingle();
        }
    }
}
