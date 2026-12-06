using System;
using System.Collections.Generic;
using System.Linq;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="Dictionary{TKey,TValue}"/>.
    /// </summary>
    // ReSharper disable once InconsistentNaming
    public static class IDictionaryExtensions
    {
        #region Methods
        /// <summary>
        /// Counts the total number of elements contained in the arrays which are the values of the given <see cref="IDictionary{TKey,TValue}"/>.
        /// </summary>
        /// <typeparam name="K"><see cref="Type"/> of the <see cref="IDictionary{TKey,TValue}.Keys"/>.</typeparam>
        /// <typeparam name="V"><see cref="Type"/> of the <see cref="IDictionary{TKey,TValue}.Values"/>.</typeparam>
        /// <param name="_Dictionary">The <see cref="IDictionary{TKey,TValue}"/> containing the arrays to be counted.</param>
        /// <returns>The total count of elements in all arrays contained in the dictionary.</returns>
        public static int Count<K, V>(this IDictionary<K, V[]> _Dictionary)
        {
            return _Dictionary.Values.Sum(_Value => _Value.Length);
        }

        /// <summary>
        /// Set all <see cref="Dictionary{TKey,TValue}.Values"/> of this <see cref="IDictionary{TKey,TValue}"/> to the given <c>_Value</c>.
        /// </summary>
        /// <param name="_Dictionary">The <see cref="IDictionary{TKey,TValue}"/> to set the <see cref="Dictionary{TKey,TValue}.Values"/> of.</param>
        /// <param name="_Value">The value to set.</param>
        /// <typeparam name="K">The <see cref="Type"/> of the <see cref="KeyValuePair{TKey,TValue}.Key"/>.</typeparam>
        /// <typeparam name="V">The <see cref="Type"/> of the <see cref="KeyValuePair{TKey,TValue}.Value"/>.</typeparam>
        public static void SetAll<K,V>(this IDictionary<K,V> _Dictionary, V _Value)
        {
            foreach (var _key in _Dictionary.Keys.ToArray())
            {
                _Dictionary[_key] = _Value;
            }
        }
        #endregion
    }
}