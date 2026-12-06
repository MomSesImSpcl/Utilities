using NUnit.Framework;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// EditMode tests for <see cref="Filename"/>.
    /// </summary>
    internal sealed class FilenameTests
    {
        #region Methods
        /// <summary>
        /// <see cref="Filename.EscapeFilename"/> replaces <c>/</c> (invalid on every platform) with its hex code between two <c>$</c>.
        /// </summary>
        [Test]
        public void EscapeFilename_InvalidCharacter_IsHexEscaped()
        {
            Assert.AreEqual("a$2F$b", Filename.EscapeFilename("a/b"));
        }

        /// <summary>
        /// <see cref="Filename.UnescapeFilename"/> restores what <see cref="Filename.EscapeFilename"/> escaped.
        /// </summary>
        [Test]
        public void UnescapeFilename_EscapedName_RoundTrips()
        {
            Assert.AreEqual("a/b", Filename.UnescapeFilename(Filename.EscapeFilename("a/b")));
        }
        #endregion
    }
}
