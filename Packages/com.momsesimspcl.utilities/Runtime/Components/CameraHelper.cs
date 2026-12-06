#nullable enable
#if MOMSESIMSPCL_UI_MODULE
using System;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains helper methods and an instance of the <see cref="UnityEngine.Camera"/>. <br/>
    /// <b>Must not be on the same <see cref="GameObject"/> as the <see cref="UnityEngine.Camera"/> <see cref="Component"/>, this <see cref="Component"/> must be a child of the <see cref="Camera.main"/> <see cref="UnityEngine.Camera"/> <see cref="GameObject"/> in the scene.</b>
    /// </summary>
    [ExecuteInEditMode]
    public sealed class CameraHelper : MonoBehaviour
    {
        #region Fields
        /// <summary>
        /// The active <see cref="CameraHelper"/>, or <c>null</c> when none exists.
        /// </summary>
        private static CameraHelper? instance;
        /// <summary>
        /// <see cref="Screen"/>.<see cref="Screen.width"/>.
        /// </summary>
        private int width = Screen.width;
        /// <summary>
        /// <see cref="Screen"/>.<see cref="Screen.height"/>.
        /// </summary>
        private int height = Screen.height;
        /// <summary>
        /// Reference to the <see cref="UnityEngine.Camera"/> in the scene.
        /// </summary>
#pragma warning disable CS0108, CS0114
        private Camera camera;
#pragma warning restore CS0108, CS0114
        #endregion
        
        #region Properties
        /// <summary>
        /// <see cref="camera"/>.
        /// </summary>
        public static Camera Camera => instance!.camera;
        #endregion

        #region Events
        /// <summary>
        /// Is fired when the aspect ratio of the <see cref="camera"/> changes.
        /// </summary>
        public static event Action OnAspectRatioChanged;
        #endregion
        
        #region Methods
        private void Awake()
        {
            // Inlined from the removed SingletonMonoBehaviour; replaced by a plain screen-size watcher in a later version.
            if (instance && instance != this)
            {
                if (Application.isPlaying)
                {
                    Destroy(base.gameObject);
                }
                
                return;
            }
            
            instance = this;
            this.camera = base.GetComponentInParent<Camera>();
            
            if (!base.GetComponent<Camera>()) // Must not be "is", otherwise this will return "false" for some reason.
            {
                var _canvas = base.GetComponent<Canvas>();
                
                if (!_canvas) // Must not be "is", must be "==".
                {
                    _canvas = base.gameObject.AddComponent<Canvas>();
                }
                
                _canvas.renderMode = RenderMode.ScreenSpaceCamera;
                _canvas.worldCamera = this.camera;
            }
#if UNITY_EDITOR
            else
            {
                Debug.LogWarning($"{nameof(CameraHelper)} must not be on the same GameObject as the Camera, it must be a child of the Camera GameObject.");
                base.Invoke(nameof(DestroyThis), float.Epsilon);
            }
#endif
        }

#if UNITY_EDITOR
        /// <summary>
        /// Destroy this component.
        /// </summary>
        private void DestroyThis() => DestroyImmediate(this);
#endif
        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }
        
        private void OnRectTransformDimensionsChange()
        {
            var _width = Screen.width;
            var _height = Screen.height;

            if (_width != this.width || _height != this.height)
            {
                this.width = _width;
                this.height = _height;
                
                OnAspectRatioChanged?.Invoke();
            }
        }
        #endregion
    }
}
#endif
