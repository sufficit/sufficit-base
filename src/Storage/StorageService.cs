using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Sufficit.Storage
{
    public enum StorageService
    {
        [EnumMember(Value = "local")]
        LOCAL,

        [EnumMember(Value = "gcloud")]
        GOOGLE_CLOUD,

        [EnumMember(Value = "aws")]
        AWS_S3,

        /// <summary>
        ///     The HTTP is a direct link (url) to the file, not a storage service
        /// </summary>
        [EnumMember(Value = "http")]
        HTTP,

        /// <summary>
        ///     MEGA S4 object storage (S3 API). Appended last: the API sends this enum as a number,
        ///     so clients built before it keep deserializing.
        /// </summary>
        [EnumMember(Value = "mega")]
        MEGA_S4,
    }
}
