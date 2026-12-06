using Unity.Mathematics;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="float3"/>.
    /// </summary>
    public static class Float3Extensions
    {
        #region Methods
        /// <summary>
        /// Returns the average of the three components.
        /// </summary>
        /// <param name="_Float3">The <see cref="float3"/> to average.</param>
        /// <returns>The average of <c>x</c>, <c>y</c> and <c>z</c>.</returns>
        public static float Average(this float3 _Float3)
        {
            return math.csum(_Float3) / 3f;
        }

        /// <summary>
        /// Converts Euler angles in degrees to a <see cref="quaternion"/>, applied in Unity's order: Z, then X, then Y. <br/>
        /// <i>Same as <see cref="Quaternion.Euler(Vector3)"/>; use <see cref="quaternion.Euler(float3, math.RotationOrder)"/> with radians for another order.</i>
        /// </summary>
        /// <param name="_EulerDegrees">The X, Y and Z angles in degrees.</param>
        /// <returns>The rotation described by <paramref name="_EulerDegrees"/>.</returns>
        public static quaternion EulerDegreesToQuaternion(this float3 _EulerDegrees)
        {
            return quaternion.Euler(math.radians(_EulerDegrees));
        }

        /// <summary>
        /// Oscillates around this <see cref="float3"/>.
        /// </summary>
        /// <param name="_Float3">The <see cref="float3"/> to oscillate around.</param>
        /// <param name="_RealtimeSinceStartup"><see cref="Time"/>.<see cref="Time.realtimeSinceStartup"/>.</param>
        /// <param name="_StartTime">Subtracted from <paramref name="_RealtimeSinceStartup"/>.</param>
        /// <param name="_OscillationSpeed">Controls the speed of the oscillation.</param>
        /// <param name="_FadeInDuration">Time in seconds it takes to fade into the starting oscillation value.</param>
        /// <param name="_XAmplitude">Controls how far the <see cref="float3.x"/> value can move from its original value.</param>
        /// <param name="_YAmplitude">Controls how far the <see cref="float3.y"/> value can move from its original value.</param>
        /// <param name="_ZAmplitude">Controls how far the <see cref="float3.z"/> value can move from its original value.</param>
        /// <param name="_InvertDirection">Inverts the direction of the oscillation if <c>true</c>.</param>
        /// <param name="_NoiseMultiplier">Higher values increase the randomness, but also the speed.</param>
        /// <param name="_XFrequency">Controls the oscillation speed on the <see cref="float3.x"/>-axis.</param>
        /// <param name="_YFrequency">Controls the oscillation speed on the <see cref="float3.y"/>-axis.</param>
        /// <param name="_ZFrequency">Controls the oscillation speed on the <see cref="float3.z"/>-axis.</param>
        /// <returns>This <see cref="float3"/> with the applied oscillation.</returns>
        public static float3 Oscillate(this float3 _Float3, float _RealtimeSinceStartup, float _StartTime, float _OscillationSpeed, float _FadeInDuration, float _XAmplitude, float _YAmplitude, float _ZAmplitude, bool _InvertDirection = false, float _NoiseMultiplier = .5f, float _XFrequency = 1.75f, float _YFrequency = 1.25f, float _ZFrequency = .5f)
        {
            var _timeSinceStart = _RealtimeSinceStartup - _StartTime;
            var _fadeInMultiplier = math.min(1f, _timeSinceStart / _FadeInDuration);
            var _time = _timeSinceStart * _OscillationSpeed;
            var _sinX = math.sin(_time * _XFrequency);
            var _sinY = math.sin(_time * _YFrequency);
            var _sinZ = math.sin(_time * _ZFrequency);
            var _noise = _time * _NoiseMultiplier;
            var _noiseX = noise.snoise(new float3(_noise, 0f, 0f)) * 2 - 1;
            var _noiseY = noise.snoise(new float3(0f, _noise, 0f)) * 2 - 1;
            var _noiseZ = noise.snoise(new float3(0f, 0f, _noise)) * 2 - 1;
            var _direction = (!_InvertDirection).ToSign();
            var _x = _Float3.x + (_sinX + _noiseX) * (_XAmplitude * .5f) * _direction * _fadeInMultiplier;
            var _y = _Float3.y + (_sinY + _noiseY) * (_YAmplitude * .5f) * _direction * _fadeInMultiplier;
            var _z = _Float3.z + (_sinZ + _noiseZ) * (_ZAmplitude * .5f) * _direction * _fadeInMultiplier;

            return new float3(_x, _y, _z);
        }

        /// <summary>
        /// Returns this <see cref="float3"/> with a different <see cref="float3.x"/>.
        /// </summary>
        /// <param name="_Float3">The <see cref="float3"/> to copy.</param>
        /// <param name="_X">The new <see cref="float3.x"/>.</param>
        /// <returns>A copy of <paramref name="_Float3"/> with <see cref="float3.x"/> set to <paramref name="_X"/>.</returns>
        public static float3 WithX(this float3 _Float3, float _X)
        {
            _Float3.x = _X;
            return _Float3;
        }

        /// <summary>
        /// Returns this <see cref="float3"/> with a different <see cref="float3.y"/>.
        /// </summary>
        /// <param name="_Float3">The <see cref="float3"/> to copy.</param>
        /// <param name="_Y">The new <see cref="float3.y"/>.</param>
        /// <returns>A copy of <paramref name="_Float3"/> with <see cref="float3.y"/> set to <paramref name="_Y"/>.</returns>
        public static float3 WithY(this float3 _Float3, float _Y)
        {
            _Float3.y = _Y;
            return _Float3;
        }

        /// <summary>
        /// Returns this <see cref="float3"/> with a different <see cref="float3.z"/>.
        /// </summary>
        /// <param name="_Float3">The <see cref="float3"/> to copy.</param>
        /// <param name="_Z">The new <see cref="float3.z"/>.</param>
        /// <returns>A copy of <paramref name="_Float3"/> with <see cref="float3.z"/> set to <paramref name="_Z"/>.</returns>
        public static float3 WithZ(this float3 _Float3, float _Z)
        {
            _Float3.z = _Z;
            return _Float3;
        }

        /// <summary>
        /// Returns this <see cref="float3"/> with a different <see cref="float3.x"/> and <see cref="float3.y"/>.
        /// </summary>
        /// <param name="_Float3">The <see cref="float3"/> to copy.</param>
        /// <param name="_X">The new <see cref="float3.x"/>.</param>
        /// <param name="_Y">The new <see cref="float3.y"/>.</param>
        /// <returns>A copy of <paramref name="_Float3"/> with the new <c>x</c> and <c>y</c>.</returns>
        public static float3 WithXY(this float3 _Float3, float _X, float _Y)
        {
            _Float3.x = _X;
            _Float3.y = _Y;
            return _Float3;
        }

        /// <summary>
        /// Returns this <see cref="float3"/> with <see cref="float3.x"/> and <see cref="float3.y"/> set to the same value.
        /// </summary>
        /// <param name="_Float3">The <see cref="float3"/> to copy.</param>
        /// <param name="_Value">The new <c>x</c> and <c>y</c>.</param>
        /// <returns>A copy of <paramref name="_Float3"/> with <c>x</c> and <c>y</c> set to <paramref name="_Value"/>.</returns>
        public static float3 WithXY(this float3 _Float3, float _Value)
        {
            return _Float3.WithXY(_Value, _Value);
        }

        /// <summary>
        /// Returns this <see cref="float3"/> with a different <see cref="float3.x"/> and <see cref="float3.z"/>.
        /// </summary>
        /// <param name="_Float3">The <see cref="float3"/> to copy.</param>
        /// <param name="_X">The new <see cref="float3.x"/>.</param>
        /// <param name="_Z">The new <see cref="float3.z"/>.</param>
        /// <returns>A copy of <paramref name="_Float3"/> with the new <c>x</c> and <c>z</c>.</returns>
        public static float3 WithXZ(this float3 _Float3, float _X, float _Z)
        {
            _Float3.x = _X;
            _Float3.z = _Z;
            return _Float3;
        }

        /// <summary>
        /// Returns this <see cref="float3"/> with <see cref="float3.x"/> and <see cref="float3.z"/> set to the same value.
        /// </summary>
        /// <param name="_Float3">The <see cref="float3"/> to copy.</param>
        /// <param name="_Value">The new <c>x</c> and <c>z</c>.</param>
        /// <returns>A copy of <paramref name="_Float3"/> with <c>x</c> and <c>z</c> set to <paramref name="_Value"/>.</returns>
        public static float3 WithXZ(this float3 _Float3, float _Value)
        {
            return _Float3.WithXZ(_Value, _Value);
        }

        /// <summary>
        /// Returns this <see cref="float3"/> with a different <see cref="float3.y"/> and <see cref="float3.z"/>.
        /// </summary>
        /// <param name="_Float3">The <see cref="float3"/> to copy.</param>
        /// <param name="_Y">The new <see cref="float3.y"/>.</param>
        /// <param name="_Z">The new <see cref="float3.z"/>.</param>
        /// <returns>A copy of <paramref name="_Float3"/> with the new <c>y</c> and <c>z</c>.</returns>
        public static float3 WithYZ(this float3 _Float3, float _Y, float _Z)
        {
            _Float3.y = _Y;
            _Float3.z = _Z;
            return _Float3;
        }

        /// <summary>
        /// Returns this <see cref="float3"/> with <see cref="float3.y"/> and <see cref="float3.z"/> set to the same value.
        /// </summary>
        /// <param name="_Float3">The <see cref="float3"/> to copy.</param>
        /// <param name="_Value">The new <c>y</c> and <c>z</c>.</param>
        /// <returns>A copy of <paramref name="_Float3"/> with <c>y</c> and <c>z</c> set to <paramref name="_Value"/>.</returns>
        public static float3 WithYZ(this float3 _Float3, float _Value)
        {
            return _Float3.WithYZ(_Value, _Value);
        }
        #endregion
    }
}
