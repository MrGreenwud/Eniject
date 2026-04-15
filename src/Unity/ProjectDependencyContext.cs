using UnityEngine;
using UnityEngine.Assertions;

namespace Eniject.Unity
{
    public static class ProjectDependencyContext
    {
        public static IDependencyResolver Resolver { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            var prefab = Resources.Load<GameObject>("ProjectContext");

            if (prefab == null) 
                return;

            Assert.IsTrue(prefab.TryGetComponent(out MonoDependencyContext c), 
                "Failed to load valid 'ProjectContext' prefab from Resources: " +
                "missing SceneDependencyContext component!");

            var sceneInstance = UnityEngine.Object.Instantiate(prefab, Vector3.zero, Quaternion.identity);
            sceneInstance.name = "[Project Dependency Context]";
            UnityEngine.Object.DontDestroyOnLoad(sceneInstance);
            var component = sceneInstance.GetComponent<MonoDependencyContext>();
            component.Build(null);
            Resolver = component.Resolver;
        }
    }
}