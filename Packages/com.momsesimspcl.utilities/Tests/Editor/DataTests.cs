using System;
using System.Collections.Generic;
using System.IO;
using MomSesImSpcl.Utilities.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// EditMode tests for the data types in <c>Runtime/Data</c> (group D).
    /// </summary>
    internal sealed class DataTests
    {
        #region Methods
        /// <summary>
        /// <see cref="ArrayBackedList{T}"/> checks indices against <see cref="ArrayBackedList{T}.Count"/>; v4 checked only the capacity and lost or exposed items.
        /// </summary>
        [Test]
        public void ArrayBackedList_ChecksCount()
        {
            var _list = new ArrayBackedList<int>(8) { 1, 2, 3 };

            Assert.Throws<ArgumentOutOfRangeException>(() => _ = _list[3]);
            Assert.Throws<ArgumentOutOfRangeException>(() => _list[3] = 0);
            Assert.Throws<ArgumentOutOfRangeException>(() => _list.RemoveAt(5));
            Assert.Throws<ArgumentOutOfRangeException>(() => _list.Insert(4, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ArrayBackedList<int>(-1));
            Assert.AreEqual(3, _list.Count);

            _list.Insert(3, 4);
            _list.Insert(0, 0);
            CollectionAssert.AreEqual(new[] { 0, 1, 2, 3, 4 }, _list.AsSpan().ToArray());

            _list.RemoveAt(1);
            _list.RemoveAtUnordered(0);
            CollectionAssert.AreEqual(new[] { 4, 2, 3 }, _list.AsSpan().ToArray());
            Assert.IsTrue(_list.Remove(2));
            Assert.AreEqual(1, _list.IndexOf(3));
        }

        /// <summary>
        /// <see cref="ArrayBackedList{T}.Clear"/> keeps the buffer; the enumerator detects changes.
        /// </summary>
        [Test]
        public void ArrayBackedList_ClearKeepsBufferAndEnumeratorChecksVersion()
        {
            var _list = new ArrayBackedList<int>(new List<int> { 1, 2, 3, 4, 5 });
            var _capacity = _list.Capacity;

            _list.Clear();
            Assert.AreEqual(0, _list.Count);
            Assert.AreEqual(_capacity, _list.Capacity);
            _list.TrimExcess();
            Assert.AreEqual(0, _list.Capacity);

            _list.AddRange(Yield());
            var _sum = 0;

            foreach (var _item in _list)
            {
                _sum += _item;
            }

            Assert.AreEqual(6, _sum);
            Assert.Throws<InvalidOperationException>(() =>
            {
                foreach (var _ in _list)
                {
                    _list.Add(0);
                }
            });

            static IEnumerable<int> Yield()
            {
                yield return 1;
                yield return 2;
                yield return 3;
            }
        }

        /// <summary>
        /// <see cref="ArrayBackedList{T}"/> keeps its count through Unity serialization; v4 lost it.
        /// </summary>
        [Test]
        public void ArrayBackedList_SerializesCount()
        {
            var _holder = ScriptableObject.CreateInstance<ListHolder>();

            try
            {
                _holder.list = new ArrayBackedList<int>(8) { 7, 8 };
                var _json = JsonUtility.ToJson(_holder);
                var _copy = ScriptableObject.CreateInstance<ListHolder>();
                JsonUtility.FromJsonOverwrite(_json, _copy);

                Assert.AreEqual(2, _copy.list.Count);
                Assert.AreEqual(8, _copy.list.Capacity);
                Assert.AreEqual(8, _copy.list.MinSize);
                Assert.AreEqual(8, _copy.list[1]);
                Object.DestroyImmediate(_copy);
            }
            finally
            {
                Object.DestroyImmediate(_holder);
            }
        }

        /// <summary>
        /// <see cref="PooledArray{T}"/> bounds access to its length; <c>default</c> disposes safely.
        /// </summary>
        [Test]
        public void PooledArray_Bounded()
        {
            using (var _array = PooledArray<int>.Rent(3))
            {
                Assert.AreEqual(3, _array.AsSpan().Length);
                _array[2] = 5;
                Assert.AreEqual(5, _array.Array[2]);
                Assert.Throws<IndexOutOfRangeException>(() => _ = _array[3]);
            }

            using (var _empty = PooledArray<int>.Rent(0))
            {
                Assert.IsTrue(_empty.IsEmpty);
            }

            Assert.DoesNotThrow(() => default(PooledArray<int>).Dispose());
            Assert.Throws<ArgumentOutOfRangeException>(() => PooledArray<int>.Rent(-1));
        }

        /// <summary>
        /// <see cref="ObservableDictionary{TKey,TValue}"/>: <see cref="ObservableDictionary{TKey,TValue}.Clear"/> works (v4 always threw), removing a pair checks the value (v4 ignored it), updates fire only on change.
        /// </summary>
        [Test]
        public void ObservableDictionary_Events()
        {
            var _dictionary = new ObservableDictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var _log = new List<string>();
            _dictionary.ItemAdded += (_Key, _Value) => _log.Add($"+{_Key}={_Value}");
            _dictionary.ItemUpdated += (_Key, _Value) => _log.Add($"~{_Key}={_Value}");
            _dictionary.ItemRemoved += (_Key, _Value) => _log.Add($"-{_Key}={_Value}");
            _dictionary.Cleared += () => _log.Add("clear");

            _dictionary["a"] = 1;
            _dictionary["A"] = 1;
            _dictionary["A"] = 2;
            _dictionary.Add("b", 3);
            Assert.IsFalse(_dictionary.Remove(new KeyValuePair<string, int>("b", 4)));
            Assert.IsTrue(_dictionary.Remove(new KeyValuePair<string, int>("b", 3)));
            Assert.IsTrue(_dictionary.Remove("a"));
            _dictionary.Add("c", 5);
            _dictionary.Clear();
            _dictionary.Clear();

            CollectionAssert.AreEqual(new[] { "+a=1", "~A=2", "+b=3", "-b=3", "-a=2", "+c=5", "clear" }, _log);
            Assert.AreEqual(0, _dictionary.Count);
        }

        /// <summary>
        /// <see cref="InterfaceReference{T}"/> is false for a destroyed target (v4 returned true and handed out the destroyed object); the drawer resolves components on a <see cref="GameObject"/>.
        /// </summary>
        [Test]
        public void InterfaceReference_DestroyedIsFalse()
        {
            var _holder = ScriptableObject.CreateInstance<ListHolder>();
            var _reference = new InterfaceReference<ISerializationCallbackReceiver>(_holder);

            Assert.IsTrue(_reference);
            Assert.AreSame(_holder, _reference.Interface);


            Object.DestroyImmediate(_holder);
            Assert.IsFalse(_reference);
            Assert.IsNull(_reference.Interface);
            Assert.IsFalse((InterfaceReference<ISerializationCallbackReceiver>)null);

            var _gameObject = new GameObject("Test", typeof(RectTransform));

            try
            {
                Assert.AreSame(_gameObject.transform, InterfaceReferenceDrawer.Resolve(_gameObject, typeof(System.Collections.IEnumerable)));
                Assert.IsNull(InterfaceReferenceDrawer.Resolve(_gameObject, typeof(IDisposable)));
                Assert.AreSame(_gameObject, InterfaceReferenceDrawer.Resolve(_gameObject, typeof(Object)));
            }
            finally
            {
                Object.DestroyImmediate(_gameObject);
            }
        }

        /// <summary>
        /// An asset saved with the v4 field name <c>interfaceReference</c> still loads its target.
        /// </summary>
        [Test]
        public void InterfaceReference_LoadsV4FieldName()
        {
            const string PATH = "Assets/InterfaceReferenceTest.asset";
            var _holder = ScriptableObject.CreateInstance<InterfaceReferenceHolder>();
            _holder.reference = new InterfaceReference<ScriptableObject>(_holder);

            try
            {
                AssetDatabase.CreateAsset(_holder, PATH);
                AssetDatabase.SaveAssets();

                var _fullPath = Path.GetFullPath(PATH);
                var _yaml = File.ReadAllText(_fullPath);
                StringAssert.Contains("\n    target: ", _yaml);
                File.WriteAllText(_fullPath, _yaml.Replace("\n    target: ", "\n    interfaceReference: "));

                _holder.reference = null;
                AssetDatabase.ImportAsset(PATH, ImportAssetOptions.ForceUpdate);

                var _loaded = AssetDatabase.LoadAssetAtPath<InterfaceReferenceHolder>(PATH);
                Assert.AreSame(_loaded, _loaded.reference.Interface);
            }
            finally
            {
                AssetDatabase.DeleteAsset(PATH);
            }
        }

        /// <summary>
        /// <see cref="SerializedDictionary{TKey,TValue}"/> keeps rows with a duplicate or missing key in the list, leaves them out of the dictionary, and rebuilds the list only after a change through code.
        /// </summary>
        [Test]
        public void SerializedDictionary_IgnoresBadRows()
        {
            var _holder = ScriptableObject.CreateInstance<DictionaryHolder>();
            var _destroyed = ScriptableObject.CreateInstance<DictionaryHolder>();

            try
            {
                _holder.objects.Add(_destroyed, 1);
                _holder.objects.Add(_holder, 2);
                var _objectsJson = JsonUtility.ToJson(_holder);
                Object.DestroyImmediate(_destroyed);
                JsonUtility.FromJsonOverwrite(_objectsJson, _holder);
                JsonUtility.FromJsonOverwrite("{\"names\":{\"list\":[{\"key\":\"a\",\"value\":1},{\"key\":\"a\",\"value\":2},{\"key\":\"b\",\"value\":3}]}}", _holder);

                Assert.AreEqual(2, _holder.names.Count);
                Assert.AreEqual(1, _holder.names["a"]);
                Assert.AreEqual(1, _holder.objects.Count);
                Assert.AreEqual(2, _holder.objects[_holder]);

                using (var _serializedObject = new SerializedObject(_holder))
                {
                    Assert.AreEqual("Ignored rows:\nElement 1 repeats the key of element 0.", SerializedDictionaryDrawer.GetWarning(_serializedObject.FindProperty("names.list")));
                    Assert.AreEqual("Ignored rows:\nElement 0 has no key.", SerializedDictionaryDrawer.GetWarning(_serializedObject.FindProperty("objects.list")));
                }

                StringAssert.Contains("\"value\":2},{\"key\":\"b\"", JsonUtility.ToJson(_holder), "Not dirty: the list keeps the ignored row.");

                Assert.IsFalse(_holder.names.Remove(new KeyValuePair<string, int>("a", 2)));
                Assert.IsTrue(_holder.names.Remove(new KeyValuePair<string, int>("a", 1)));
                StringAssert.Contains("\"names\":{\"list\":[{\"key\":\"b\",\"value\":3}]}", JsonUtility.ToJson(_holder), "Dirty: the list is rebuilt from the dictionary.");
            }
            finally
            {
                Object.DestroyImmediate(_holder);
            }
        }
        #endregion

        #region Types
        /// <summary>
        /// Holds serialized fields for the tests.
        /// </summary>
        private sealed class ListHolder : ScriptableObject, ISerializationCallbackReceiver
        {
            /// <summary>
            /// The list to serialize.
            /// </summary>
            public ArrayBackedList<int> list;

            /// <inheritdoc/>
            public void OnBeforeSerialize() { }

            /// <inheritdoc/>
            public void OnAfterDeserialize() { }
        }

        /// <summary>
        /// Holds <see cref="SerializedDictionary{TKey,TValue}"/>s to serialize.
        /// </summary>
        private sealed class DictionaryHolder : ScriptableObject
        {
            /// <summary>
            /// A dictionary with string keys.
            /// </summary>
            public SerializedDictionary<string, int> names = new();
            /// <summary>
            /// A dictionary with <see cref="Object"/> keys.
            /// </summary>
            public SerializedDictionary<Object, int> objects = new();
        }
        #endregion
    }
}
