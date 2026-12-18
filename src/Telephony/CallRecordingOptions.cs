using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sufficit.Telephony
{
    public class CallRecordingOptions
    {
        /// <summary>
        /// Used to configure options
        /// </summary>
        public const string SECTIONNAME = nameof(Sufficit) + ":" + nameof(Telephony) + ":CallRecording";

        /// <summary>
        /// List of SSH Call Recording Providers Individual Options
        /// </summary>
        public HashSet<RemoteServer>? SSHProviders { get; set; }

        /// <summary>Read-only recording sources that require SSH public-key authentication.</summary>
        public CallRecordingSshKeyOptions[] KeyProviders { get; set; } = Array.Empty<CallRecordingSshKeyOptions>();
    }

    public sealed class CallRecordingSshKeyOptions
    {
        public string Node { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public int Port { get; set; } = 22;
        public string User { get; set; } = string.Empty;
        public string PrivateKeyPath { get; set; } = string.Empty;
        public string HostKeySha256 { get; set; } = string.Empty;
    }
}
