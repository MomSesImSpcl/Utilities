#nullable enable
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// A <see cref="Dictionary{TKey,TValue}"/> that Unity can serialize and show in the Inspector, as a list of key/value pairs. <br/>
    /// <i>The serialized list is the source: rows with a duplicate or missing key stay in the list, marked in the Inspector, and are left out of the dictionary until fixed. The first row of a key wins.</i> <br/>
    /// <i>The list is rebuilt from the dictionary only after a change through code, e.g. <see cref="Add"/>; that drops the ignored rows, and the order then follows the dictionary.</i> <br/>
    /// <b>Keeps both the list and the dictionary in memory. A comparer passed to a constructor is lost when Unity creates the instance from serialized data.</b>
    /// </summary>
    /// <typeparam name="TKey">The type of the keys.</typeparam>
    /// <typeparam name="TValue">The type of the values.</typeparam>
    [Serializable]
    public sealed class SerializedDictionary<TKey, TValue> : IDictionary<TKey, TValue>, IReadOnlyDictionary<TKey, TValue>, ISerializationCallbackReceiver where TKey : notnull
    {
        #region Inspector Fields
        [Tooltip("The entries. Rows with a duplicate or empty key are ignored.")]
        [SerializeField] private List<SerializedKeyValuePair<TKey, TValue>> list = new();
        #endregion

        #region Fields
        /// <summary>
        /// The entries of <see cref="list"/> with a valid, unique key.
        /// </summary>
        [NonSerialized] private Dictionary<TKey, TValue> dictionary;
        /// <summary>
        /// Whether <see cref="dictionary"/> changed since <see cref="list"/> was last rebuilt from it.
        /// </summary>
        [NonSerialized] private bool dirty;
        #endregion

        #region Indexer
        /// <summary>
        /// Gets the value of <c>_Key</c>, or adds or replaces it.
        /// </summary>
        /// <param name="_Key">The key.</param>
        /// <exception cref="KeyNotFoundException">When getting a key that doesn't exist.</exception>
        public TValue this[TKey _Key]
        {
            get => this.dictionary[_Key];
            set
            {
                this.dictionary[_Key] = value;
                this.dirty = true;
            }
        }
        #endregion

        #region Properties
        /// <summary>
        /// The keys, enumerable without allocating.
        /// </summary>
        public Dictionary<TKey, TValue>.KeyCollection Keys => this.dictionary.Keys;
        /// <summary>
        /// The values, enumerable without allocating.
        /// </summary>
        public Dictionary<TKey, TValue>.ValueCollection Values => this.dictionary.Values;
        /// <summary>
        /// The number of entries in the dictionary, without the ignored rows.
        /// </summary>
        public int Count => this.dictionary.Count;
        /// <inheritdoc/>
        ICollection<TKey> IDictionary<TKey, TValue>.Keys => this.dictionary.Keys;
        /// <inheritdoc/>
        ICollection<TValue> IDictionary<TKey, TValue>.Values => this.dictionary.Values;
        /// <inheritdoc/>
        IEnumerable<TKey> IReadOnlyDictionary<TKey, TValue>.Keys => this.dictionary.Keys;
        /// <inheritdoc/>
        IEnumerable<TValue> IReadOnlyDictionary<TKey, TValue>.Values => this.dictionary.Values;
        /// <summary>
        /// Always false.
        /// </summary>
        bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly => false;
        #endregion

        #region Constructors
        /// <summary>
        /// Creates an empty <see cref="SerializedDictionary{TKey,TValue}"/>.
        /// </summary>
        public SerializedDictionary()
        {
            this.dictionary = new Dictionary<TKey, TValue>();
        }

        /// <summary>
        /// Creates an empty <see cref="SerializedDictionary{TKey,TValue}"/> that compares keys with <c>_Comparer</c>. <br/>
        /// <b>The comparer is lost when Unity creates the instance from serialized data.</b>
        /// </summary>
        /// <param name="_Comparer">Compares the keys.</param>
        public SerializedDictionary(IEqualityComparer<TKey> _Comparer)
        {
            this.dictionary = new Dictionary<TKey, TValue>(_Comparer);
        }

        /// <summary>
        /// Creates a <see cref="SerializedDictionary{TKey,TValue}"/> with the entries of <c>_Dictionary</c>.
        /// </summary>
        /// <param name="_Dictionary">The entries to copy.</param>
        /// <param name="_Comparer">Compares the keys; <c>null</c> for <see cref="EqualityComparer{T}.Default"/>. <b>Lost when Unity creates the instance from serialized data.</b></param>
        public SerializedDictionary(IDictionary<TKey, TValue> _Dictionary, IEqualityComparer<TKey>? _Comparer = null)
        {
            this.dictionary = new Dictionary<TKey, TValue>(_Dictionary, _Comparer);
            this.dirty = true;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Adds an entry.
        /// </summary>
        /// <param name="_Key">The key.</param>
        /// <param name="_Value">The value.</param>
        /// <exception cref="ArgumentException">When the key already exists.</exception>
        public void Add(TKey _Key, TValue _Value)
        {
            this.dictionary.Add(_Key, _Value);
            this.dirty = true;
        }

        /// <inheritdoc cref="Add(TKey, TValue)"/>
        /// <param name="_Item">The entry.</param>
        void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> _Item)
        {
            this.Add(_Item.Key, _Item.Value);
        }

        /// <summary>
        /// Removes the entry with <c>_Key</c>.
        /// </summary>
        /// <param name="_Key">The key.</param>
        /// <returns>True if the entry was removed, false if the key doesn't exist.</returns>
        public bool Remove(TKey _Key)
        {
            var _removed = this.dictionary.Remove(_Key);
            this.dirty |= _removed;
            return _removed;
        }

        /// <summary>
        /// Removes the entry only if both its key and its value match <c>_Item</c>.
        /// </summary>
        /// <param name="_Item">The entry to remove.</param>
        /// <returns>True if the entry was removed, false if the key doesn't exist or has a different value.</returns>
        public bool Remove(KeyValuePair<TKey, TValue> _Item)
        {
            var _removed = ((ICollection<KeyValuePair<TKey, TValue>>)this.dictionary).Remove(_Item);
            this.dirty |= _removed;
            return _removed;
        }

        /// <summary>
        /// Removes every entry, including the ignored rows.
        /// </summary>
        public void Clear()
        {
            this.dictionary.Clear();
            this.dirty = true;
        }

        /// <summary>
        /// Gets the value of <c>_Key</c>.
        /// </summary>
        /// <param name="_Key">The key.</param>
        /// <param name="_Value">The value; <c>default</c> when the method returns false.</param>
        /// <returns>True if the key exists, false otherwise.</returns>
        public bool TryGetValue(TKey _Key, out TValue _Value)
        {
            return this.dictionary.TryGetValue(_Key, out _Value);
        }

        /// <summary>
        /// Checks if <c>_Key</c> exists.
        /// </summary>
        /// <param name="_Key">The key.</param>
        /// <returns>True if the key exists, false otherwise.</returns>
        public bool ContainsKey(TKey _Key)
        {
            return this.dictionary.ContainsKey(_Key);
        }

        /// <inheritdoc/>
        bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> _Item)
        {
            return ((ICollection<KeyValuePair<TKey, TValue>>)this.dictionary).Contains(_Item);
        }

        /// <inheritdoc/>
        void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] _Array, int _ArrayIndex)
        {
            ((ICollection<KeyValuePair<TKey, TValue>>)this.dictionary).CopyTo(_Array, _ArrayIndex);
        }

        /// <summary>
        /// Returns an enumerator over the entries, without allocating.
        /// </summary>
        /// <returns>The <see cref="Dictionary{TKey,TValue}.Enumerator"/>.</returns>
        public Dictionary<TKey, TValue>.Enumerator GetEnumerator()
        {
            return this.dictionary.GetEnumerator();
        }

        /// <inheritdoc/>
        IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
        {
            return this.dictionary.GetEnumerator();
        }

        /// <inheritdoc/>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.dictionary.GetEnumerator();
        }

        /// <summary>
        /// Checks if a serialized key can't be used: <c>null</c>, or a missing or destroyed <see cref="Object"/>.
        /// </summary>
        /// <param name="_Key">The key to check.</param>
        /// <returns>True if the key can't be used, false otherwise.</returns>
        private static bool IsMissing(TKey _Key)
        {
            return _Key is null || (_Key is Object _object && _object == null);
        }

        /// <summary>
        /// Rebuilds the list from the dictionary, only after a change through code.
        /// </summary>
        void ISerializationCallbackReceiver.OnBeforeSerialize()
        {
            if (!this.dirty)
            {
                return;
            }

            this.list.Clear();

            foreach (var _pair in this.dictionary)
            {
                this.list.Add(_pair);
            }

            this.dirty = false;
        }

        /// <summary>
        /// Rebuilds the dictionary from the list, leaving out rows with a duplicate or missing key.
        /// </summary>
        void ISerializationCallbackReceiver.OnAfterDeserialize()
        {
            this.list ??= new List<SerializedKeyValuePair<TKey, TValue>>();
            this.dictionary ??= new Dictionary<TKey, TValue>(this.list.Count);
            this.dictionary.Clear();

            foreach (var _pair in this.list)
            {
                if (!IsMissing(_pair.Key))
                {
                    this.dictionary.TryAdd(_pair.Key, _pair.Value);
                }
            }

            this.dirty = false;
        }
        #endregion
    }
}
