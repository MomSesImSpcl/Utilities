using MomSesImSpcl.Utilities;
using UnityEditor;
using UnityEngine;

namespace MomSesImSpcl.Utilities.Editor
{
    /// <summary>
    /// Custom editor for <see cref="PositionViewer"/>.
    /// </summary>
    [CustomEditor(typeof(PositionViewer))]
    public sealed class PositionViewerEditor : UnityEditor.Editor
    {
        #region Fields
        /// <summary>
        /// <see cref="PositionViewer"/>.
        /// </summary>
        private PositionViewer positionViewer;
        #endregion
        
        #region Methods
        private void OnEnable()
        {
            this.positionViewer = (PositionViewer)base.target;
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
            
            var _transform = this.positionViewer.transform;
            var _rectTransform = _transform as RectTransform;
            
            this.positionViewer.IsRectTransform = _rectTransform;
            
            this.positionViewer.Position = _transform.position;
            this.positionViewer.Min = _rectTransform?.TransformPoint(_rectTransform.rect.min) ?? Vector2.zero;
            this.positionViewer.Max = _rectTransform?.TransformPoint(_rectTransform.rect.max) ?? Vector2.zero;
            
            this.positionViewer.LocalPosition = _transform.localPosition;
            this.positionViewer.LocalMin = _rectTransform is not null ? (Vector2)_rectTransform.localPosition + _rectTransform.rect.min : Vector2.zero;
            this.positionViewer.LocalMax = _rectTransform is not null ? (Vector2)_rectTransform.localPosition + _rectTransform.rect.max : Vector2.zero;
        }
        #endregion
    }
}