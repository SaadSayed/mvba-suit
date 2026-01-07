using MvbaCore;

namespace SuitSystem.Core.Service
{
    public class ChatChannel : NamedConstant<ChatChannel>
    {
        public static readonly ChatChannel AeridyAndDevCriticalErrors = new ChatChannel("Aeridy and Dev", "668f2733.mvbalaw.com@amer.teams.ms", NotificationSeverity.Warning);
        public static readonly ChatChannel DataLoads = new ChatChannel("dataloads", "478d226d.mvbalaw.com@amer.teams.ms", NotificationSeverity.Warning);
        public static readonly ChatChannel EFileErrors = new ChatChannel("eFileErrors", "caae0f26.mvbalaw.com@amer.teams.ms", NotificationSeverity.Warning);
        public static readonly ChatChannel EFileActivity = new ChatChannel("eFileActivity", "78520d09.mvbalaw.com@amer.teams.ms", NotificationSeverity.Error);
        public static readonly ChatChannel MessageProcessor = new ChatChannel("Message processor", "750f5f65.mvbalaw.com@amer.teams.ms", NotificationSeverity.Warning);
        public static readonly ChatChannel DevInternalCriticalErrors = new ChatChannel("dev-internal", "402bbf60.mvbalaw.com@amer.teams.ms", NotificationSeverity.Warning);
        public static readonly ChatChannel ImpactMessages = new ChatChannel("iMPACT messages", "c1e0a22d.mvbalaw.com@amer.teams.ms", NotificationSeverity.Warning);
        public static readonly ChatChannel Technology = new ChatChannel("Technology", AeridyAndDevCriticalErrors.EmailAddress, NotificationSeverity.Warning);

        /// <summary>
        /// </summary>
        /// <param name="keyAndName"></param>
        /// <param name="emailAddress">channel -> three dots -> get email address</param>
        /// <param name="minSeverityToSendNotification"></param>
        private ChatChannel(string keyAndName, string emailAddress = "", NotificationSeverity minSeverityToSendNotification = NotificationSeverity.Info)
        {
            Name = keyAndName;
            EmailAddress = emailAddress;
            MinSeverityToSendNotification = minSeverityToSendNotification;
            Add(keyAndName, this);
        }

        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        // ReSharper disable once MemberCanBePrivate.Global
        public string Name { get; }
        public string EmailAddress { get; }
        public NotificationSeverity MinSeverityToSendNotification { get; }
    }
}