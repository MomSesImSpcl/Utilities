using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Helper class to display every position value of a <see cref="Transform"/>/<see cref="RectTransform"/> in the inspector.
    /// </summary>
    public sealed class PositionViewer : EditorComponent
    {
#if UNITY_EDITOR
        #region Inspector Fields
        [Header("World")]
        
        [Tooltip("Position in world space.")]
        [SerializeField] private Vector3 position;
        
        [Header("Rect Transform")]
        [Tooltip("Minimum corner position in world space.")]
        [SerializeField] private Vector2 min;
        
        [Tooltip("Maximum corner position in world space.")]
        [SerializeField] private Vector2 max;
        
        [Header("Local")]
        
        [Tooltip("Position in local space.")]
        [SerializeField] private Vector3 localPosition;
        
        [Header("Rect Transform")]
        [Tooltip("Minimum corner position in local space.")]
        [SerializeField] private Vector2 localMin;
        
        [Tooltip("Maximum corner position in local space.")]
        [SerializeField] private Vector2 localMax;
        #endregion
        #region Properties
        /// <summary>
        /// Will be <c>true</c> if this <see cref="Transform"/> is a <see cref="RectTransform"/>.
        /// </summary>
        internal bool IsRectTransform { get; set; }
        
        /// <summary>
        /// <see cref="position"/>.
        /// </summary>
        internal Vector3 Position { get => this.position; set => this.position = value; }
        /// <summary>
        /// <see cref="min"/>.
        /// </summary>
        internal Vector2 Min { get => this.min; set => this.min = value; }
        /// <summary>
        /// <see cref="max"/>.
        /// </summary>
        internal Vector2 Max { get => this.max; set => this.max = value; }
        
        /// <summary>
        /// <see cref="localPosition"/>.
        /// </summary>
        internal Vector3 LocalPosition { get => this.localPosition; set => this.localPosition = value; }
        /// <summary>
        /// <see cref="localMin"/>.
        /// </summary>
        internal Vector2 LocalMin { get => this.localMin; set => this.localMin = value; }
        /// <summary>
        /// <see cref="localMax"/>.
        /// </summary>
        internal Vector2 LocalMax { get => this.localMax; set => this.localMax = value; }
        #endregion
        
#endif
    }
}