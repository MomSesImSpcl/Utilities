using NUnit.Framework;
using UnityEngine;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// EditMode tests for <see cref="LayerMaskExtensions"/>.
    /// </summary>
    internal sealed class LayerMaskExtensionsTests
    {
        #region Methods
        /// <summary>
        /// <see cref="LayerMaskExtensions.Contains"/> is <c>true</c> exactly for the layers whose bit is set, including layer <c>31</c> (the sign bit).
        /// </summary>
        [TestCase(0, true)]
        [TestCase(3, true)]
        [TestCase(31, true)]
        [TestCase(1, false)]
        [TestCase(30, false)]
        public void Contains_MatchesSetBits(int _Layer, bool _Expected)
        {
            LayerMask _layerMask = (1 << 0) | (1 << 3) | (1 << 31);

            Assert.AreEqual(_Expected, _layerMask.Contains(_Layer));
        }

        /// <summary>
        /// <see cref="LayerMaskExtensions.Contains"/> is <c>false</c> for a layer outside <c>0</c> to <c>31</c>, where a plain shift would wrap around to a valid layer.
        /// </summary>
        [TestCase(-1)]
        [TestCase(32)]
        [TestCase(35)]
        public void Contains_OutOfRangeLayer_ReturnsFalse(int _Layer)
        {
            LayerMask _layerMask = ~0;

            Assert.IsFalse(_layerMask.Contains(_Layer));
        }
        #endregion
    }
}
