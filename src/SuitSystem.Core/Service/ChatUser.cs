using System;
using System.Linq;

using MvbaCore;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Service
{
    public class ChatUser : NamedConstant<ChatUser>
    {
        public static readonly ChatUser Aeridy = new ChatUser("@aeridy", "x", false);
        public static readonly ChatUser Clinton = new ChatUser("@clinton", "csheppard", true, "CSHEPPARD", "CSHEPPARD-", "IMPACTWEB-TEST");
        public static readonly ChatUser Weston = new ChatUser("@wbinford", "wbinford", true, "WBINFORD", "IMPACTWEB-TEST");
        public static readonly ChatUser Matthew = new ChatUser("@Matthew Thornton​", "mthornton", false, "mthornton-vs17", "IMPACTWEB-TEST");

        private ChatUser(string key, string impactLoginName, bool canFixMessageProcessor, params string[] machineNames)
        {
            ImpactLoginName = impactLoginName;
            CanFixMessageProcessor = canFixMessageProcessor;
            foreach (var machineName in machineNames)
            {
                Add(machineName, this);
            }

            if (!machineNames.Any(x => x.Equals(impactLoginName, StringComparison.CurrentCultureIgnoreCase)))
            {
                Add(impactLoginName, this);
            }

            Add(@"notesvr\" + impactLoginName, this);
            Add(key, this);
        }

        public string ImpactLoginName { get; }
        public bool CanFixMessageProcessor { get; }

        public static ChatUser GetFor(User user)
        {
            return GetFor(user.LoginName);
        }
    }
}