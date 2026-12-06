using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Provides utility methods for working with filenames, including escaping and unescaping
    /// characters that are not valid in filenames.
    /// </summary>
    public static class Filename
    {
        #region Constants
        /// <summary>
        /// A constant character used as a wrapper to encapsulate invalid filename characters
        /// in their escaped hexadecimal representation.
        /// </summary>
        private const char WRAPPER = '$';
        #endregion

        #region Properties
        /// <summary>
        /// Regular expression used to identify escaped invalid filename characters in their wrapped hexadecimal representation.
        /// </summary>
        private static Regex FromFilenameRegex { get; } = new(InitFromFilenameRegex());
        /// <summary>
        /// An array containing characters that are not allowed in filenames.
        /// These characters will be used to identify and escape invalid filename characters.
        /// </summary>
        private static HashSet<char> InvalidFilenameCharacters { get; } = new(Path.GetInvalidFileNameChars());
        #endregion
        
        #region Methods
        /// <summary>
        /// Initializes the <see cref="FromFilenameRegex"/> with its <see cref="Regex"/> pattern.
        /// </summary>
        /// <returns>The <see cref="Regex"/> pattern <see cref="string"/> that is used in <see cref="FromFilenameRegex"/>.</returns>
        private static string InitFromFilenameRegex() => string.Concat("\\", WRAPPER.ToString(), ".*?\\", WRAPPER.ToString());
        
        /// <summary>
        /// Unescapes all characters that were previously escaped in a filename string and returns the original characters.
        /// </summary>
        /// <param name="_Filename">The <see cref="string"/> with escaped characters to unescape.</param>
        /// <returns>The <c>_Filename</c> with all escaped characters converted back to their original form.</returns>
        public static string UnescapeFilename(string _Filename)
        {
            return FromFilenameRegex.Replace(_Filename, _Match =>
            {
                var _pattern = string.Concat("\\", WRAPPER.ToString());
                var _hexValue = _Match.Value.ExtractBetween(_pattern, _pattern);
                
                return ((char)Convert.ToInt32(_hexValue, 16)).ToString();
            });
        }

        /// <summary>
        /// Escapes all characters in a filename that are not valid in filenames,
        /// converting them to a hexadecimal representation wrapped in a special character.
        /// </summary>
        /// <param name="_Filename">The <see cref="string"/> containing characters to escape.</param>
        /// <returns>The <c>_Filename</c> with all invalid characters converted to their hexadecimal representations.</returns>
        public static string EscapeFilename(string _Filename)
        {
            var _stringBuilder = new System.Text.StringBuilder(_Filename.Length);
            
            foreach (var _character in _Filename)
            {
                if (InvalidFilenameCharacters.Contains(_character))
                {
                    _stringBuilder.Append(WRAPPER);
                    _stringBuilder.Append(((int)_character).ToString("X2"));
                    _stringBuilder.Append(WRAPPER);
                }
                else
                {
                    _stringBuilder.Append(_character);
                }
            }
            
            return _stringBuilder.ToString();
        }
        #endregion
    }
}