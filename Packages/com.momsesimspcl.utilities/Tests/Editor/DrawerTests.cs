using MomSesImSpcl.Utilities.Editor;
using NUnit.Framework;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// Tests for the property drawers.
    /// </summary>
    internal sealed class DrawerTests
    {
        #region Methods
        /// <summary>
        /// <see cref="ElementNameDrawer"/> uses the last index of a nested path (v4 used the first) and the default label outside a collection or past the names.
        /// </summary>
        [Test]
        public void ElementNameDrawer_Labels()
        {
            Assert.AreEqual(3, ElementNameDrawer.GetElementIndex("a.Array.data[2].b.Array.data[3]"));
            Assert.AreEqual(12, ElementNameDrawer.GetElementIndex("a.Array.data[12]"));
            Assert.AreEqual(-1, ElementNameDrawer.GetElementIndex("a.Array.data[2].b"));

            Assert.AreEqual("Wave 2", ElementNameDrawer.GetLabel(new ElementNameAttribute("Wave"), 2));
            Assert.AreEqual("Wave", ElementNameDrawer.GetLabel(new ElementNameAttribute("Wave", false), 2));
            Assert.IsNull(ElementNameDrawer.GetLabel(new ElementNameAttribute("Wave"), -1));

            var _names = new ElementNamesAttribute("Head", "Body");
            Assert.AreEqual("Body", ElementNameDrawer.GetLabel(_names, 1));
            Assert.IsNull(ElementNameDrawer.GetLabel(_names, 2));
            Assert.AreEqual("Head 0", ElementNameDrawer.GetLabel(new ElementNamesAttribute(true, "Head"), 0));
        }
        #endregion
    }
}
