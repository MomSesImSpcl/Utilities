#if MOMSESIMSPCL_UGUI
using TMPro;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Displays the current fps in a <see cref="TextMeshProUGUI"/> <see cref="Component"/>.
    /// </summary>
    [RequireComponent(typeof(TextMeshProUGUI))]
    public sealed class FPS : MonoBehaviour
    {
        #region Fields
        /// <summary>
        /// The <see cref="TextMeshProUGUI"/> <see cref="Component"/> that displays the FPS.
        /// </summary>
        private TextMeshProUGUI fpsText;
        /// <summary>
        /// <see cref="FPSCounter"/>.
        /// </summary>
        private FPSCounter fpsCounter;
        /// <summary>
        /// The value <see cref="fpsText"/> shows; <c>-1</c> until the first update.
        /// </summary>
        private int shownFps = -1;
        #endregion
        
        #region Methods
        private void Awake()
        {
            this.fpsText = base.GetComponent<TextMeshProUGUI>();
        }

        private void Update()
        {
            this.fpsCounter.Update(Time.unscaledDeltaTime);
            var _fps = this.fpsCounter.RoundedFps;

            if (_fps != this.shownFps)
            {
                this.shownFps = _fps;
                this.fpsText.SetText("{0}", _fps);
            }
        }
        #endregion
    }
}
#endif