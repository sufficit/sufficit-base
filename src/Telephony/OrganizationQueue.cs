using System;

namespace Sufficit.Telephony
{
    /// <summary>One queue of the current queue service, as listed in <see cref="Organization"/>.</summary>
    public class OrganizationQueue
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public Guid? MusicClassId { get; set; }
    }
}
