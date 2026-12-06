#if MOMSESIMSPCL_UGUI
using TMPro;
using UnityEngine.EventSystems;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="TMP_InputField"/>.
    /// </summary>
    public static class TMPInputFieldExtensions
    {
        #region Methods
        /// <summary>
        /// Ends editing, clears the text selection and, if the field is the <see cref="EventSystem"/>'s selection, deselects it. <br/>
        /// <i>Deactivating alone leaves the field selected, so the next Submit input activates it again.</i>
        /// </summary>
        /// <param name="_InputField">The <see cref="TMP_InputField"/> to deselect.</param>
        public static void Deselect(this TMP_InputField _InputField)
        {
            // Deactivate before releasing: DeactivateInputField marks the selection as still active.
            _InputField.DeactivateInputField();
            _InputField.ReleaseSelection();

            var _eventSystem = EventSystem.current;

            if (_eventSystem != null && _eventSystem.currentSelectedGameObject == _InputField.gameObject)
            {
                _eventSystem.SetSelectedGameObject(null);
            }
        }
        #endregion
    }
}
#endif
