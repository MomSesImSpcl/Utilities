using MomSesImSpcl.Utilities.Editor;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// Tests for the components and their editor support.
    /// </summary>
    internal sealed class ComponentTests
    {
        #region Methods
        /// <summary>
        /// <see cref="EditorOnlyStripper"/> removes editor-only components, inactive ones included, and development objects only outside development builds.
        /// </summary>
        [Test]
        public void EditorOnlyStripper_Strips()
        {
            var _parent = new GameObject("Development", typeof(DevelopmentMonoBehaviour));
            var _child = new GameObject("Nested development", typeof(DevelopmentMonoBehaviour));
            var _commented = new GameObject("Commented", typeof(InspectorComment));
            _child.transform.SetParent(_parent.transform);
            _commented.SetActive(false);

            try
            {
                EditorOnlyStripper.Strip(SceneManager.GetActiveScene(), true);
                Assert.IsTrue(_child);
                Assert.IsTrue(_commented);
                Assert.IsFalse(_commented.GetComponent<InspectorComment>());

                EditorOnlyStripper.Strip(SceneManager.GetActiveScene(), false);
                Assert.IsFalse(_parent);
                Assert.IsFalse(_child);
                Assert.IsTrue(_commented);
            }
            finally
            {
                Object.DestroyImmediate(_parent);
                Object.DestroyImmediate(_commented);
            }
        }
        #endregion
    }
}
