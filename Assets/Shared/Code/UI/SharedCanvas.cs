using FieldDay;
using FieldDay.SharedState;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne
{
    /// <summary>
    /// Canvas elements used across the game
    /// </summary>
    public class SharedCanvas : SharedStateComponent, IRegistrationCallbacks
    {
        [SerializeField] private FaderController Fader;

        #region IRegistration Callbacks

        public void OnDeregister()
        {
        }

        public void OnRegister()
        {
            Fader.Hide();
        }

        #endregion // IRegistration Callbacks
    }
}
