using UnityEngine;

namespace Eniject.Unity
{
    public abstract class SceneInstaller : MonoBehaviour, IInstaller
    {
        public abstract void Install(IDependencyRegister register);
    }
}