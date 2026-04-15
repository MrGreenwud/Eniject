using System;

namespace Eniject.Unity
{
    public sealed class GameObjectDependencyContext : MonoDependencyContext
    {
        protected override Lazy<IDependencyResolver> GetParent()
        {
            var parentTransform = transform.parent;
            MonoDependencyContext parentContext = null;

            while(parentTransform != null)
            {
                if(parentTransform.TryGetComponent(out parentContext))
                    break;
                
                parentTransform = parentTransform.parent;
            }

            if(parentContext != null)
                return new (() => parentContext.Resolver);

            if(SceneDependencyContext.TryGetResolver(gameObject.scene, out var parentResolver))
                return new (() => parentResolver);

            return null;
        }
    }
}