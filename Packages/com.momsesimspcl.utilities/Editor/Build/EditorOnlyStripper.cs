using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MomSesImSpcl.Utilities.Editor
{
    /// <summary>
    /// Removes every <see cref="EditorComponent"/>, and in non-development builds every <see cref="GameObject"/> with a <see cref="DevelopmentMonoBehaviour"/>, from each scene of a player build. <br/>
    /// <i>Does nothing when a scene loads in Play Mode.</i>
    /// </summary>
    internal sealed class EditorOnlyStripper : IProcessSceneWithReport
    {
        #region Properties
        /// <inheritdoc/>
        public int callbackOrder => 0;
        #endregion

        #region Methods
        /// <summary>
        /// Strips <c>_Scene</c> during a player build.
        /// </summary>
        /// <param name="_Scene">The scene being built.</param>
        /// <param name="_Report">The build report; <c>null</c> when the scene loads in Play Mode.</param>
        public void OnProcessScene(Scene _Scene, BuildReport _Report)
        {
            if (_Report == null)
            {
                return;
            }

            Strip(_Scene, (_Report.summary.options & BuildOptions.Development) != 0);
        }

        /// <summary>
        /// Removes the editor-only components and, outside development builds, the development objects of <c>_Scene</c>, inactive ones included.
        /// </summary>
        /// <param name="_Scene">The scene to strip.</param>
        /// <param name="_DevelopmentBuild">True to keep <see cref="DevelopmentMonoBehaviour"/> objects, false to remove them.</param>
        internal static void Strip(Scene _Scene, bool _DevelopmentBuild)
        {
            foreach (var _root in _Scene.GetRootGameObjects())
            {
                if (!_DevelopmentBuild)
                {
                    foreach (var _development in _root.GetComponentsInChildren<DevelopmentMonoBehaviour>(true))
                    {
                        // Destroying a parent already destroyed the objects below it.
                        if (_development)
                        {
                            Object.DestroyImmediate(_development.gameObject);
                        }
                    }
                }

                if (!_root)
                {
                    continue;
                }

                foreach (var _component in _root.GetComponentsInChildren<EditorComponent>(true))
                {
                    Object.DestroyImmediate(_component);
                }
            }
        }
        #endregion
    }
}
