using System.Runtime.CompilerServices;
using Unity.Mathematics;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="float"/>.
    /// </summary>
    public static class FloatExtensions
    {
        #region Methods
        /// <summary>
        /// Clamps this <see cref="float"/> between the given min and max value.
        /// </summary>
        /// <param name="_Float">The <see cref="float"/> to clamp.</param>
        /// <param name="_ClampMin">The minimum value this <see cref="float"/> can have.</param>
        /// <param name="_ClampMax">The maximum value this <see cref="float"/> can have.</param>
        /// <returns>This <see cref="float"/> clamped between the given min and max value.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Clamp(this float _Float, float _ClampMin, float _ClampMax)
        {
            return math.clamp(_Float, _ClampMin, _ClampMax);
        }

        /// <summary>
        /// Oscillates around this <see cref="float"/>.
        /// </summary>
        /// <param name="_Float">The <see cref="float"/> to oscillate around.</param>
        /// <param name="_OscillationSpeed">Controls the speed of the oscillation.</param>
        /// <param name="_Amplitude">Controls how far the value can move from its original value.</param>
        /// <param name="_InvertDirection">Inverts the direction of the oscillation if <c>true</c>.</param>
        /// <param name="_NoiseMultiplier">Higher values increase the randomness, but also the speed.</param>
        /// <param name="_SineFrequency">Controls the oscillation speed.</param>
        /// <returns>This <see cref="float"/> with the applied oscillation.</returns>
        public static float Oscillate(this float _Float, float _OscillationSpeed, float _Amplitude, bool _InvertDirection = false, float _NoiseMultiplier = .5f, float _SineFrequency = 1.5f)
        {
            var _amplitude = Mathf.Max((_Amplitude - Mathf.Abs(_Float)) * .5f, 0f);
            var _scaledTime = Time.realtimeSinceStartup * _OscillationSpeed;
            var _noise = Mathf.PerlinNoise1D(_scaledTime * _NoiseMultiplier) * 2 - 1;
            var _sin = Mathf.Sin(_scaledTime * _SineFrequency);
            var _direction = (!_InvertDirection).AsSignedInt();
            
            return _Float * _direction + (_noise + _sin) * _amplitude;
        }
        #endregion
    }
}