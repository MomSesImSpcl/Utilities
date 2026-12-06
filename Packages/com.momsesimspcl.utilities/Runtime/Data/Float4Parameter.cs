using System;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Holds 4 <see cref="float"/> values.
    /// </summary>
    [Serializable]
    public struct Float4Parameter
    {
        #region Inspector Fields
        [Tooltip("Holds the 4 float values.")]
        [SerializeField] private Vector4 vector4;
        [Tooltip("Will be false when this Vector4 should be treated as not set.")]
        [SerializeField] private bool hasValue;
        #endregion
        
        #region Properties
        /// <summary>
        /// <see cref="vector4"/>.
        /// </summary>
        public Vector4 Vector4 => this.vector4;
        /// <summary>
        /// <see cref="hasValue"/>.
        /// </summary>
        public bool HasValue => this.hasValue;
        #endregion
        
        #region Operators
        #endregion
        
        #region Constructors
        /// <summary>
        /// <see cref="Float4Parameter"/>.
        /// </summary>
        /// <param name="_X"><see cref="Vector4.x"/>.</param>
        /// <param name="_Y"><see cref="Vector4.y"/>.</param>
        /// <param name="_Z"><see cref="Vector4.z"/>.</param>
        /// <param name="_W"><see cref="Vector4.w"/>.</param>
        /// <param name="_HasValue"><see cref="hasValue"/>.</param>
        public Float4Parameter(float _X = 0, float _Y = 0, float _Z = 0, float _W = 0, bool _HasValue = true)
        {
            this.vector4 = new Vector4(_X, _Y, _Z, _W);
            this.hasValue = _HasValue;
        }
        
        /// <summary>
        /// <see cref="Float4Parameter"/>.
        /// </summary>
        /// <param name="_Vector4"><see cref="vector4"/>.</param>
        /// <param name="_HasValue"><see cref="hasValue"/>.</param>
        public Float4Parameter(Vector4 _Vector4, bool _HasValue)
        {
            this.vector4 = _Vector4;
            this.hasValue = _HasValue;
        }
        
        /// <summary>
        /// <see cref="Float4Parameter"/>.
        /// </summary>
        /// <param name="_Vector3"><see cref="vector4"/>.</param>
        /// <param name="_HasValue"><see cref="hasValue"/>.</param>
        public Float4Parameter(Vector3 _Vector3, bool _HasValue)
        {
            this.vector4 = _Vector3;
            this.hasValue = _HasValue;
        }
        
        /// <summary>
        /// <see cref="Float4Parameter"/>.
        /// </summary>
        /// <param name="_Vector2"><see cref="vector4"/>.</param>
        /// <param name="_HasValue"><see cref="hasValue"/>.</param>
        public Float4Parameter(Vector2 _Vector2, bool _HasValue)
        {
            this.vector4 = _Vector2;
            this.hasValue = _HasValue;
        }
        
        /// <summary>
        /// <see cref="Float4Parameter"/>.
        /// </summary>
        /// <param name="_Quaternion"><see cref="vector4"/>.</param>
        /// <param name="_HasValue"><see cref="hasValue"/>.</param>
        public Float4Parameter(Quaternion _Quaternion, bool _HasValue)
        {
            this.vector4 = _Quaternion.ToVector4();
            this.hasValue = _HasValue;
        }
        #endregion
        
        #region Methods
        /// <summary>
        /// Returns <see cref="vector4"/>.
        /// </summary>
        /// <returns><see cref="vector4"/>.</returns>
        public override string ToString()
        {
            return this.vector4.ToString();
        }
        
#if UNITY_EDITOR
        /// <summary>
        /// Will be fired when the value of <see cref="vector4"/> changes.
        /// </summary>
        /// <param name="_">The new value.</param>
        private void Vector4Changed(Vector4 _)
        {
            this.hasValue = true;
        }
#endif
        #endregion
    }
}