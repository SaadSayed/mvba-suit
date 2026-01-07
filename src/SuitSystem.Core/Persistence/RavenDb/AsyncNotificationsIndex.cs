using System;
using System.Linq;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Persistence.RavenDb
{
    public class AsyncNotificationsIndex : AbstractIndexCreationTask<RavenAsyncNotification, AsyncNotificationsIndex.AsyncNotificationRow>
    {
        public AsyncNotificationsIndex()
        {
            Map = notifications =>
                from notification in notifications
                select new AsyncNotificationRow
                {
                    Date = notification.Date,
                    UserKey = notification.UserKey,
                    Alert = notification.Alert,
                    ControlNumber = notification.ControlNumber,
                    Id = notification.Id
                };

            Index(x=>x.UserKey, FieldIndexing.Exact);
            Store(x=>x.Id, FieldStorage.No);
        }

        public class AsyncNotificationRow
        {
            public string Id { get; set; }
            public string ControlNumber { get; set; }
            public string UserKey { get; set; }
            public DateTime Date { get; set; }
            public Alert Alert { get; set; }
        }
    }
}