using System;
using UnityEngine;
using UnityEngine.Assertions;

namespace Eniject.Unity
{
    [DefaultExecutionOrder(-9000)]
    public class MonoDependencyContext : MonoBehaviour
    {
        [SerializeField] private SceneInstaller[] _sceneInstallers;
        [SerializeField] private ScriptableInstaller[] _scriptableInstallers;
        
        public IDependencyResolver Resolver { get; private set; }

        private void Awake()
        {
            if(Resolver == null)
                Build();
        }

        public void Build() => Build(GetParent());

        public void Build(Lazy<IDependencyResolver> parent)
        {
            Assert.IsNull(Resolver, "This MonoDependencyContext already build!");

            var dependencyContext = new DependencyContext();
            
            foreach (var installer in _sceneInstallers)
                installer.Install(dependencyContext);

            foreach (var installer in _scriptableInstallers)
                installer.Install(dependencyContext);

            Resolver = parent == null ? 
                dependencyContext.BuildMapped() 
                : dependencyContext.BuildMappedScope(parent);

            OnBuild();
        }

        protected virtual Lazy<IDependencyResolver> GetParent() => null;
        protected virtual void OnBuild() { }
    }
}