using System;
using System.Collections.Generic;
using System.Text;

namespace Sufficit.Telephony
{
    /// <summary>
    ///     Hangs up on the caller and calls back, connecting to the account callback destination
    /// </summary>
    public class CallBack : Destination, IDestination, IFriendly
    {
        /// <summary>
        ///     Native entry point for an incoming call
        /// </summary>
        public const string ASTERISKCONTEXT = "sufficit-app-callback-request";

        /// <summary>
        ///     Retired context. Only recognizes old saved destinations; no node loads it
        /// </summary>
        public const string FREEPBXCONTEXT = "app-sufficit-callback";
        public const string FRIENDLYNAME = "CallBack";

        #region IMPLEMENT INTERFACE IFRIENDLY

        string IFriendly.ToFriendly() => FRIENDLYNAME;

        #endregion
        #region IMPLEMENT INTERFACE IDESTINATION

        string IDestination.TypeName => nameof(CallBack);

        #endregion
        public override string Asterisk => $"{ASTERISKCONTEXT},s,1";

        public override string? Description => "Default CallBack Application";
    }
}
