using System.Runtime.CompilerServices;
using Unity.Mathematics;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Utility struct to calculate the current frames per second.
    /// </summary>
    public struct FPSCounter
    {
        #region Constants
        /// <summary>
        /// The default smoothing factor.
        /// </summary>
        private const float SMOOTING_FACTOR = .1f;
        #endregion
        
        #region Fields
        /// <summary>
        /// Stores the smoothed <see cref="Time.deltaTime"/>, representing the duration of aframe.
        /// </summary>
        private float deltaTime;
        #endregion
        
        #region Operators
        #endregion
        
        #region Methods
        /// <summary>
        /// Calculates the current Frames Per Second.
        /// </summary>
        /// <param name="_SmoothingFactor">
        /// Higher values make the calculation more sensitive to changes, lower values make it more stable over time. <br/>
        /// <b>Should be between <c>0</c> and <c>1</c>.</b>
        /// </param>
        /// <returns>The current Frames Per Second.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public float FloatFPS(float _SmoothingFactor = SMOOTING_FACTOR)
        {
            return 1 / (this.deltaTime += (Time.unscaledDeltaTime - this.deltaTime) * _SmoothingFactor);
        }

        /// <summary>
        /// Calculates the current Frames Per Second.
        /// </summary>
        /// <param name="_SmoothingFactor">
        /// Higher values make the calculation more sensitive to changes, lower values make it more stable over time. <br/>
        /// <b>Should be between <c>0</c> and <c>1</c>.</b>
        /// </param>
        /// <returns>The current Frames Per Second.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IntFPS(float _SmoothingFactor = SMOOTING_FACTOR)
        {
            return (int)math.round(this.FloatFPS(_SmoothingFactor));
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override string ToString()
        {
            return this.IntFPS().ToString();
        }
        #endregion
    }
}