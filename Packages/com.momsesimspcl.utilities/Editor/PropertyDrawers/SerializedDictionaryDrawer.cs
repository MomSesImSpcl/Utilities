using System.Text;
using UnityEditor;
using UnityEngine;

namespace MomSesImSpcl.Utilities.Editor
{
    /// <summary>
    /// Draws a <see cref="SerializedDictionary{TKey,TValue}"/> as its list of pairs, with a warning for each row the dictionary ignores (duplicate or empty key).
    /// </summary>
    [CustomPropertyDrawer(typeof(SerializedDictionary<,>))]
    public sealed class SerializedDictionaryDrawer : PropertyDrawer
    {
        #region Constants
        /// <summary>
        /// The name of the serialized list in <see cref="SerializedDictionary{TKey,TValue}"/>.
        /// </summary>
        private const string LIST = "list";
        #endregion

        #region Methods
        /// <summary>
        /// Draws the list and, below it, the warning.
        /// </summary>
        /// <param name="_Position">The rectangle to draw in.</param>
        /// <param name="_Property">The <see cref="SerializedDictionary{TKey,TValue}"/> property.</param>
        /// <param name="_Label">The label.</param>
        public override void OnGUI(Rect _Position, SerializedProperty _Property, GUIContent _Label)
        {
            var _list = _Property.FindPropertyRelative(LIST);
            var _listHeight = EditorGUI.GetPropertyHeight(_list, _Label, true);

            EditorGUI.PropertyField(new Rect(_Position.x, _Position.y, _Position.width, _listHeight), _list, _Label, true);

            if (GetWarning(_list) is { } _warning)
            {
                var _helpBox = new Rect(_Position.x, _Position.y + _listHeight + EditorGUIUtility.standardVerticalSpacing, _Position.width, GetHelpBoxHeight(_warning, _Position.width));
                EditorGUI.HelpBox(_helpBox, _warning, MessageType.Warning);
            }
        }

        /// <summary>
        /// Returns the height of the list plus the warning.
        /// </summary>
        /// <param name="_Property">The <see cref="SerializedDictionary{TKey,TValue}"/> property.</param>
        /// <param name="_Label">The label.</param>
        /// <returns>The height in pixels.</returns>
        public override float GetPropertyHeight(SerializedProperty _Property, GUIContent _Label)
        {
            var _list = _Property.FindPropertyRelative(LIST);
            var _height = EditorGUI.GetPropertyHeight(_list, _Label, true);

            if (GetWarning(_list) is { } _warning)
            {
                _height += EditorGUIUtility.standardVerticalSpacing + GetHelpBoxHeight(_warning, EditorGUIUtility.currentViewWidth);
            }

            return _height;
        }

        /// <summary>
        /// Lists the rows the dictionary ignores.
        /// </summary>
        /// <param name="_List">The serialized list of pairs.</param>
        /// <returns>The warning text, or <c>null</c> if every row is used.</returns>
        internal static string GetWarning(SerializedProperty _List)
        {
            StringBuilder _builder = null;

            for (var i = 0; i < _List.arraySize; i++)
            {
                var _key = _List.GetArrayElementAtIndex(i).FindPropertyRelative(SerializedKeyValuePair<object, object>.KEY);
                var _problem = IsMissing(_key) ? "has no key" : FindDuplicate(_List, _key, i) is var _first and >= 0 ? $"repeats the key of element {_first}" : null;

                if (_problem is not null)
                {
                    (_builder ??= new StringBuilder("Ignored rows:")).Append("\nElement ").Append(i).Append(' ').Append(_problem).Append('.');
                }
            }

            return _builder?.ToString();
        }

        /// <summary>
        /// Checks if a serialized key is empty: a missing object reference or a <c>null</c> managed reference.
        /// </summary>
        /// <param name="_Key">The key property.</param>
        /// <returns>True if the key is empty, false otherwise.</returns>
        private static bool IsMissing(SerializedProperty _Key)
        {
            return _Key.propertyType switch
            {
                SerializedPropertyType.ObjectReference => _Key.objectReferenceValue == null,
                SerializedPropertyType.ManagedReference => _Key.managedReferenceValue == null,
                _ => false
            };
        }

        /// <summary>
        /// Finds an earlier row with the same key.
        /// </summary>
        /// <param name="_List">The serialized list of pairs.</param>
        /// <param name="_Key">The key property of row <c>_Index</c>.</param>
        /// <param name="_Index">The row to check.</param>
        /// <returns>The index of the first row with the same key, or <c>-1</c>.</returns>
        private static int FindDuplicate(SerializedProperty _List, SerializedProperty _Key, int _Index)
        {
            for (var i = 0; i < _Index; i++)
            {
                if (SerializedProperty.DataEquals(_List.GetArrayElementAtIndex(i).FindPropertyRelative(SerializedKeyValuePair<object, object>.KEY), _Key))
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>
        /// Measures the height of a help box.
        /// </summary>
        /// <param name="_Text">The text of the help box.</param>
        /// <param name="_Width">The available width.</param>
        /// <returns>The height in pixels.</returns>
        private static float GetHelpBoxHeight(string _Text, float _Width)
        {
            return Mathf.Max(EditorStyles.helpBox.CalcHeight(new GUIContent(_Text), _Width), EditorGUIUtility.singleLineHeight * 2f);
        }
        #endregion
    }
}
