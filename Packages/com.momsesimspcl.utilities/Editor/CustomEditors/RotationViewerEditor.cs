using MomSesImSpcl.Utilities;
using UnityEditor;

namespace MomSesImSpcl.Utilities.Editor
{
    /// <summary>
    /// Custom editor for <see cref="RotationViewer"/>.
    /// </summary>
    [CustomEditor(typeof(RotationViewer))]
    internal sealed class RotationViewerEditor : UnityEditor.Editor
    {
        #region Fields
        /// <summary>
        /// <see cref="RotationViewer"/>.
        /// </summary>
        private RotationViewer rotationViewer;
        #endregion
        
        #region Methods
        private void OnEnable()
        {
            this.rotationViewer = (RotationViewer)base.target;
            EditorApplication.update += this.RepaintInspector;
        }

        private void OnDisable()
        {
            EditorApplication.update -= this.RepaintInspector;
        }

        /// <summary>
        /// Repaints the inspector in <see cref="EditorApplication"/>.<see cref="EditorApplication.update"/>.
        /// </summary>
        private void RepaintInspector() => base.Repaint();

        public override void OnInspectorGUI()
        {
            base.DrawDefaultInspector();

            var _transform = this.rotationViewer.transform;
            
            this.rotationViewer.EulerAngles = _transform.eulerAngles;
            this.rotationViewer.SignedEulerAngles = _transform.SignedEulerAngles();
            this.rotationViewer.Rotation = _transform.rotation;
            
            this.rotationViewer.LocalEulerAngles = _transform.localEulerAngles;
            this.rotationViewer.SignedLocalEulerAngles = _transform.SignedLocalEulerAngles();
            this.rotationViewer.LocalRotation = _transform.localRotation;
        }
        #endregion
    }
}