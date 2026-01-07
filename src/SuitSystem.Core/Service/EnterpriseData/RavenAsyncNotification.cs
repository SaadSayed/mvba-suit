using System;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Messaging;

namespace SuitSystem.Core.Service.EnterpriseData
{
    [RavenDbCollectionName("AsyncNotification")]
    public class RavenAsyncNotification : IHaveStringId
    {
        public string UserKey { get; set; }
        public Alert Alert { get; set; }
        public DateTime Date { get; set; }
        public string ControlNumber { get; set; }
        public string Id => ControlNumber.ToFullyQualifiedRavenDbId<RavenAsyncNotification>();
    }
}