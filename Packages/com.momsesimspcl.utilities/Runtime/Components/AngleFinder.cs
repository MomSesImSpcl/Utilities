using JetBrains.Annotations;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Helper class to find the angle of the mouse to the position of this <see cref="GameObject"/>.
    /// </summary>
    [ExecuteAlways]
    public sealed class AngleFinder : EditorComponent
    {
#if UNITY_EDITOR
        #region Inspector Fields
        [Tooltip("The unsigned angle of the mouse position to the position of thi GameObject.")]
        [SerializeField] private float unsignedAngle;
        [Tooltip("The signed angle of the mouse position to the position of thi GameObject.")]
        [SerializeField] private float signedAngle;
        #endregion
        
        #region Fields
        /// <summary>
        /// <see cref="InspectorComment"/>.
        /// </summary>
        private InspectorComment inspectorComment;
        /// <summary>
        /// <see cref="Camera"/>.<see cref="Camera.main"/>.
        /// </summary>
        [CanBeNull] private new Camera camera;
        /// <summary>
        /// Will be <c>true</c> when any mouse button is pressed.
        /// </summary>
        private bool mouseDown;
        #endregion
        
        #region Methods
        private void OnEnable()
        {
            this.camera = Camera.main;
            this.inspectorComment = base.gameObject.AddComponent<InspectorComment>();
            this.inspectorComment.Comment = "Press any mouse button in the game view window to calculate the angle from this GameObject to the mouse.";
        }

        private void OnDestroy()
        {
            DestroyImmediate(this.inspectorComment);
        }
        
        private void OnGUI()
        {
            var _event = Event.current;
            this.mouseDown = _event.type switch
            {
                EventType.MouseDown => true,
                EventType.MouseUp => false,
                _ => this.mouseDown
            };

            if (this.mouseDown && this.camera is not null)
            {
                var _transform = base.transform;
                var _worldOrigin = _transform.position;
                var _screenOrigin = this.camera.WorldToScreenPoint(_worldOrigin);
                var _mousePosition = new Vector3(_event.mousePosition.x, _event.mousePosition.y, _screenOrigin.z);
                var _target = this.camera.ScreenToWorldPoint(_mousePosition);
                
                var _direction = _transform.forward;
                var _radius = Vector3.Distance(_worldOrigin, _target);
                this.signedAngle = _worldOrigin.ScreenHeadingTo(_target);
                this.unsignedAngle = Math.SignedToUnsignedAngle(this.signedAngle);
                
                Draw.Angle(_worldOrigin, _direction, _radius, this.signedAngle, .05f);
            }
        }
        #endregion
#endif
    }
}