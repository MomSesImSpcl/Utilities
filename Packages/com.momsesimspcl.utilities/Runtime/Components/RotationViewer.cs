using UnityEngine;

// ReSharper disable UnusedMember.Global

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Helper class to display every rotation value of a <see cref="Transform"/> in the inspector.
    /// </summary>
    public sealed class RotationViewer : EditorComponent
    {
#if UNITY_EDITOR
        #region Inspector Fields
        [Header("World")]
            
        [Tooltip("Unsigned Euler Angles.")]
        [SerializeField] private Vector3 eulerAngles;
        
        [Tooltip("Signed Euler Angles.")]
        [SerializeField] private Vector3 signedEulerAngles;
        
        [Tooltip("Quaternion Rotation.")]
        [SerializeField] private Quaternion rotation;
        
        [Header("Local")]
            
        [Tooltip("Unsigned Local Euler Angles.")]
        [SerializeField] private Vector3 localEulerAngles;
        
        [Tooltip("Signed Local Euler Angles.")]
        [SerializeField] private Vector3 signedLocalEulerAngles;
        
        [Tooltip("Local Quaternion Rotation.")]
        [SerializeField] private Quaternion localRotation;
        #endregion
        
        #region Properties
        /// <summary>
        /// <see cref="eulerAngles"/>.
        /// </summary>
        internal Vector3 EulerAngles { get => this.eulerAngles; set => this.eulerAngles = value; }
        /// <summary>
        /// <see cref="eulerAngles"/>.
        /// </summary>
        internal Vector3 SignedEulerAngles { get => this.signedEulerAngles; set => this.signedEulerAngles = value; }
        /// <summary>
        /// <see cref="eulerAngles"/>.
        /// </summary>
        internal Quaternion Rotation { get => this.rotation; set => this.rotation = value; }
        
        /// <summary>
        /// <see cref="eulerAngles"/>.
        /// </summary>
        internal Vector3 LocalEulerAngles { get => this.localEulerAngles; set => this.localEulerAngles = value; }
        /// <summary>
        /// <see cref="eulerAngles"/>.
        /// </summary>
        internal Vector3 SignedLocalEulerAngles { get => this.signedLocalEulerAngles; set => this.signedLocalEulerAngles = value; }
        /// <summary>
        /// <see cref="eulerAngles"/>.
        /// </summary>
        internal Quaternion LocalRotation { get => this.localRotation; set => this.localRotation = value; }
        #endregion
#endif
    }
}