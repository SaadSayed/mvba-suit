using System;
using System.Linq;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Persistence.RavenDb
{
	public class DataloadSearchIndex : AbstractIndexCreationTask<Dataload, DataloadSearchIndex.DataloadRow>
	{
		public DataloadSearchIndex()
		{
			Map = dataloads =>
				from dataload in dataloads
				select new DataloadRow
				{
					JurisdictionKey = dataload.JurisdictionKey,
					Key = dataload.Key,
					Id = dataload.Id,
					Purged = dataload.Status == "Purged",
                    DateReceived = dataload.DateReceived,
					LastModified = MetadataFor(dataload).Value<DateTime>("Last-Modified")
				};

			Index(x=>x.DateReceived, FieldIndexing.Search);
			Index(x=>x.LastModified, FieldIndexing.Search);
			Index(x=>x.Key, FieldIndexing.Exact);
			Index(x=>x.JurisdictionKey, FieldIndexing.Exact);
			Index(x=>x.Purged, FieldIndexing.Search);
			Store(x=>x.JurisdictionKey, FieldStorage.No);
			Store(x=>x.Id, FieldStorage.No);
		}

		public class DataloadRow : IHaveLastModified
		{
            private DateTime _lastModified;
            private DateTime? _dateReceived;
            public string JurisdictionKey { get; set; }
			public string Id { get; set; } = "";
            public string Key { get; set; }
            public DateTime LastModified
            {
                get => _lastModified.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
                set => _lastModified = value;
            }
            public bool Purged { get; set; }
            public DateTime? DateReceived
            {
                get => _dateReceived.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
                set => _dateReceived = value;
            }
        }
	}

    public interface IHaveLastModified : IHaveStringId
	{
		DateTime LastModified { get; }
	}
}