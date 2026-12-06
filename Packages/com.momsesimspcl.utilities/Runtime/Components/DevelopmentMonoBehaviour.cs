using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Base class for components whose <see cref="GameObject"/> exists only in the editor and in development builds, e.g. debug overlays. <br/>
    /// <i>The <see cref="GameObject"/> is removed from scenes when a non-development player is built. One instantiated at runtime, e.g. from a prefab, destroys itself in <see cref="Awake"/> instead.</i>
    /// </summary>
    public class DevelopmentMonoBehaviour : MonoBehaviour
    {
        #region Methods
        /// <summary>
        /// Destroys the <see cref="GameObject"/> in a non-development build. <br/>
        /// <i>Call <c>base.Awake()</c> when overriding.</i>
        /// </summary>
        protected virtual void Awake()
        {
            // Debug.isDebugBuild is also true in the editor.
            if (!Debug.isDebugBuild)
            {
                Destroy(base.gameObject);
            }
        }
        #endregion
    }
}
