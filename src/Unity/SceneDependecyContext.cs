using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.SceneManagement;

namespace Eniject.Unity
{
    [DefaultExecutionOrder(-10000)]
    public sealed class SceneDependencyContext : MonoDependencyContext
    {
        private static readonly Dictionary<Scene, IDependencyResolver> _sceneContexts = new();

        private void OnDestroy()
        {
            var scene = gameObject.scene;

            if(!scene.IsValid())
                return;

            if(_sceneContexts.ContainsKey(scene) && _sceneContexts[scene] == Resolver)
                _sceneContexts.Remove(gameObject.scene);
        }

        protected override Lazy<IDependencyResolver> GetParent() => new (() => ProjectDependencyContext.Resolver);
        
        protected override void OnBuild()
        {
            Assert.IsFalse(_sceneContexts.ContainsKey(gameObject.scene), 
                $"Scene {gameObject.scene.name} already context!");

            _sceneContexts.Add(gameObject.scene, Resolver);
        }

        public static bool ContainsResolver(Scene scene) => _sceneContexts.ContainsKey(scene);

        public static bool TryGetResolver(Scene scene, out IDependencyResolver resolver) 
            => _sceneContexts.TryGetValue(scene, out resolver);
        
        public static IDependencyResolver GetResolver(Scene scene) => _sceneContexts[scene];
    }
}