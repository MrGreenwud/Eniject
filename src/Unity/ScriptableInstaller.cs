using UnityEngine;

namespace Eniject.Unity
{
    public abstract class ScriptableInstaller : ScriptableObject, IInstaller
    {
        public abstract void Install(IDependencyRegister register);
    }
}