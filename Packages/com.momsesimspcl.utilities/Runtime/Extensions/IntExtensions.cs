using System;
using System.Runtime.CompilerServices;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="int"/>.
    /// </summary>
    public static class IntExtensions
    {
        #region Methods
        /// <summary>
        /// Converts this <see cref="int"/> to the <see cref="Enum"/> value of <typeparamref name="T"/> with the same numeric value, without boxing. <br/>
        /// <i>Works for every underlying type: the value is truncated to 1 or 2 bytes, or sign-extended to 8 bytes, like an explicit cast.</i>
        /// </summary>
        /// <param name="_Int">The numeric value of the <see cref="Enum"/> value.</param>
        /// <typeparam name="T">The <see cref="Enum"/> type to convert to.</typeparam>
        /// <returns>The <typeparamref name="T"/> value whose numeric value is <paramref name="_Int"/>.</returns>
        public static T AsEnum<T>(this int _Int) where T : unmanaged, Enum
        {
            // The size check is a JIT/IL2CPP constant per T, so only one branch remains.
            switch (Unsafe.SizeOf<T>())
            {
                case 1:
                    var _byte = (byte)_Int;
                    return Unsafe.As<byte, T>(ref _byte);
                case 2:
                    var _short = (short)_Int;
                    return Unsafe.As<short, T>(ref _short);
                case 4:
                    return Unsafe.As<int, T>(ref _Int);
                default:
                    long _long = _Int;
                    return Unsafe.As<long, T>(ref _long);
            }
        }

        /// <summary>
        /// Creates a new <see cref="NumericEnumerator"/> to iterate over a sequence of <see cref="int"/>, starting at <c>0</c> and ending at <c>_End</c>.
        /// </summary>
        /// <param name="_End"><see cref="NumericEnumerator.end"/>.</param>
        /// <returns>A new <see cref="NumericEnumerator"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NumericEnumerator GetEnumerator(this int _End)
        {
            return new NumericEnumerator(_End);
        }

        #endregion
    }
}
