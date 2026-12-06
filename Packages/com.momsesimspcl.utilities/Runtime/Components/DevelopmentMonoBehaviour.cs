using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Destroys this <see cref="GameObject"/> in non development builds.
    /// </summary>
    public class DevelopmentMonoBehaviour : MonoBehaviour
    {
        #region Methods
        protected virtual void Awake()
        {
            if (!Application.isEditor && !Debug.isDebugBuild)
            {
                Destroy(base.gameObject);
            }
        }
        #endregion
    }
}