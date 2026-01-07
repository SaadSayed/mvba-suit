using System;
using System.Linq;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Messaging;

namespace SuitSystem.Core.Persistence.RavenDb
{
	public class MessageRequestIndex : AbstractIndexCreationTask<MessageRequest, MessageRequestIndex.MessageIndexObject>
	{
		public MessageRequestIndex()
		{
			Map = messageRequests =>
				from messageRequest in messageRequests
				select new MessageIndexObject
				{
					Priority = messageRequest.Priority,
					TimeStamp = messageRequest.TimeStamp,
					RunAfter = messageRequest.RunAfter
				};

			StoreAllFields(FieldStorage.Yes);

			Index(x => x.TimeStamp, FieldIndexing.Default);
			Index(x => x.RunAfter, FieldIndexing.Default);
			Index(x => x.Priority, FieldIndexing.Search);
		}

		public class MessageIndexObject
		{
            private DateTime _timeStamp;
            private DateTime? _runAfter;
            public int Priority { get; set; }
            public DateTime TimeStamp
            {
                get => _timeStamp.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
                set => _timeStamp = value;
            }
            public DateTime? RunAfter
            {
                get => _runAfter.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
                set => _runAfter = value;
            }
        }
	}
}