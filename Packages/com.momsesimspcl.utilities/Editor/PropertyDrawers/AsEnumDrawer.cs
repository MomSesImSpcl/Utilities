using System;
using UnityEditor;
using UnityEngine;

namespace MomSesImSpcl.Utilities.Editor
{
    /// <summary>
    /// Draws an integer field marked with <see cref="AsEnumAttribute"/> as a popup of the enum's values, or as a flags field for a <see cref="FlagsAttribute"/> enum. <br/>
    /// <i>Draws a warning and the default field when the field isn't an integer or the type isn't an enum.</i>
    /// </summary>
    [CustomPropertyDrawer(typeof(AsEnumAttribute))]
    public sealed class AsEnumDrawer : PropertyDrawer
    {
        #region Methods
        /// <summary>
        /// Draws the enum field, or the warning and the default field.
        /// </summary>
        /// <param name="_Position">The rectangle to draw in.</param>
        /// <param name="_Property">The integer field.</param>
        /// <param name="_Label">The label.</param>
        public override void OnGUI(Rect _Position, SerializedProperty _Property, GUIContent _Label)
        {
            var _enumType = ((AsEnumAttribute)base.attribute).EnumType;

            if (GetError(_Property, _enumType) is { } _error)
            {
                var _helpBox = new Rect(_Position.x, _Position.y, _Position.width, EditorGUIUtility.singleLineHeight * 2f);
                EditorGUI.HelpBox(_helpBox, _error, MessageType.Warning);
                _Position.yMin = _helpBox.yMax + EditorGUIUtility.standardVerticalSpacing;
                EditorGUI.PropertyField(_Position, _Property, _Label);
                return;
            }

            _Label = EditorGUI.BeginProperty(_Position, _Label, _Property);
            EditorGUI.showMixedValue = _Property.hasMultipleDifferentValues;
            EditorGUI.BeginChangeCheck();

            var _value = GetValue(_Property, _enumType);
            _value = _enumType.IsDefined(typeof(FlagsAttribute), false) ? EditorGUI.EnumFlagsField(_Position, _Label, _value) : EditorGUI.EnumPopup(_Position, _Label, _value);

            if (EditorGUI.EndChangeCheck())
            {
                SetValue(_Property, _value);
            }

            EditorGUI.showMixedValue = false;
            EditorGUI.EndProperty();
        }

        /// <summary>
        /// Returns one line, or three with the warning.
        /// </summary>
        /// <param name="_Property">The integer field.</param>
        /// <param name="_Label">The label.</param>
        /// <returns>The height in pixels.</returns>
        public override float GetPropertyHeight(SerializedProperty _Property, GUIContent _Label)
        {
            var _height = EditorGUI.GetPropertyHeight(_Property, _Label);
            return GetError(_Property, ((AsEnumAttribute)base.attribute).EnumType) is null ? _height : _height + EditorGUIUtility.singleLineHeight * 2f + EditorGUIUtility.standardVerticalSpacing;
        }

        /// <summary>
        /// Checks if the field can be drawn as <c>_EnumType</c>.
        /// </summary>
        /// <param name="_Property">The field.</param>
        /// <param name="_EnumType">The type from <see cref="AsEnumAttribute"/>.</param>
        /// <returns>The warning text, or <c>null</c> if the field can be drawn.</returns>
        internal static string GetError(SerializedProperty _Property, Type _EnumType)
        {
            if (_EnumType is not { IsEnum: true })
            {
                return $"[AsEnum] needs an enum type, not {_EnumType?.Name ?? "null"}.";
            }

            return _Property.propertyType == SerializedPropertyType.Integer ? null : $"[AsEnum] needs an integer field, not {_Property.type}.";
        }

        /// <summary>
        /// Reads the field as a value of <c>_EnumType</c>.
        /// </summary>
        /// <param name="_Property">The integer field.</param>
        /// <param name="_EnumType">The enum type.</param>
        /// <returns>The enum value.</returns>
        internal static Enum GetValue(SerializedProperty _Property, Type _EnumType)
        {
            return _Property.numericType == SerializedPropertyNumericType.UInt64 ? (Enum)Enum.ToObject(_EnumType, _Property.ulongValue) : (Enum)Enum.ToObject(_EnumType, _Property.longValue);
        }

        /// <summary>
        /// Writes <c>_Value</c> into the field, on every selected object. <br/>
        /// <b>The enum's values must fit the field's type.</b>
        /// </summary>
        /// <param name="_Property">The integer field.</param>
        /// <param name="_Value">The enum value.</param>
        internal static void SetValue(SerializedProperty _Property, Enum _Value)
        {
            var _unsigned = Type.GetTypeCode(Enum.GetUnderlyingType(_Value.GetType())) is TypeCode.Byte or TypeCode.UInt16 or TypeCode.UInt32 or TypeCode.UInt64;
            var _bits = _unsigned ? Convert.ToUInt64(_Value) : unchecked((ulong)Convert.ToInt64(_Value));

            if (_Property.numericType == SerializedPropertyNumericType.UInt64)
            {
                _Property.ulongValue = _bits;
            }
            else
            {
                _Property.longValue = unchecked((long)_bits);
            }
        }
        #endregion
    }
}
