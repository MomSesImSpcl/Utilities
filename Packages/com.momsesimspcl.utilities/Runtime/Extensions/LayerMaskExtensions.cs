using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="LayerMask"/>.
    /// </summary>
    public static class LayerMaskExtensions
    {
        #region Constants
        /// <summary>
        /// Number of layers Unity supports, one per bit of <see cref="LayerMask.value"/>.
        /// </summary>
        private const int LAYER_COUNT = 32;
        #endregion

        #region Methods
        /// <summary>
        /// Checks whether <paramref name="_Layer"/> is part of this <see cref="LayerMask"/>.
        /// </summary>
        /// <param name="_LayerMask">The <see cref="LayerMask"/> to check.</param>
        /// <param name="_Layer">The layer index, as returned by <see cref="GameObject.layer"/>.</param>
        /// <returns><c>true</c> if <paramref name="_Layer"/> is in <paramref name="_LayerMask"/>, <c>false</c> otherwise, also for a layer outside <c>0</c> to <c>31</c>.</returns>
        public static bool Contains(this LayerMask _LayerMask, int _Layer)
        {
            // C# masks the shift count to 5 bits, so 1 << 32 would wrap to layer 0; the uint cast also rejects negative layers.
            return (uint)_Layer < LAYER_COUNT && (_LayerMask.value & (1 << _Layer)) != 0;
        }
        #endregion
    }
}
