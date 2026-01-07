using System;
using System.Linq;

using JetBrains.Annotations;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence.RavenDb
{
	public class BatchSearchIndex : AbstractIndexCreationTask<RavenBatch, BatchSearchIndex.BatchSearchFields>
	{
		public BatchSearchIndex()
		{
			Map = batches =>
				from batch in batches
				select new BatchSearchFields
				{
					Id = batch.Id,
					BatchId = batch.BatchId,
					CreatedByLoginName = batch.CreatedByLoginName,
					OwnerLoginName = batch.OwnerLoginName,
					Name = batch.Name,
					IsDefault = batch.IsDefault,
					DateCreated = batch.DateCreated,
					ControlNumber = batch.ControlNumber,
					EnterprisePropertyAccountIds = batch.EnterprisePropertyAccountIds,
					SearchTerm = batch.Name + " " + batch.OwnerLoginName + " " + batch.CreatedByLoginName + " " + batch.DateCreated == null  // *** do not replace == with is here
						? "" : batch.DateCreated.Value.ToShortDateString(),
					LastModified = MetadataFor(batch).Value<DateTime>("Last-Modified")
				};
			Index(x => x.LastModified, FieldIndexing.Search);
			Index(x => x.CreatedByLoginName, FieldIndexing.Exact);
			Index(x => x.OwnerLoginName, FieldIndexing.Exact);
			Index(x => x.Name, FieldIndexing.Search);
			Index(x => x.ControlNumber, FieldIndexing.Exact);
			Index(x => x.IsDefault, FieldIndexing.Exact);
			Index(x => x.EnterprisePropertyAccountIds, FieldIndexing.Search);
		}

		public class BatchSearchFields : IHaveLastModified
		{
            private DateTime? _dateCreated;
            private DateTime _lastModified;
            public string Id { get; set; } = "";
            public string CreatedByLoginName { get; set; }
			public string Name { get; set; }
			public string[] EnterprisePropertyAccountIds { get; set; }
			public string OwnerLoginName { get; set; }
			// ReSharper disable once UnusedAutoPropertyAccessor.Global
			public string SearchTerm { get; set; }
			public bool IsDefault { get; set; }
            // ReSharper disable once UnusedAutoPropertyAccessor.Global
            public DateTime? DateCreated
            {
                get => _dateCreated.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
                set => _dateCreated = value;
            }
            public string ControlNumber { get; set; }
            public DateTime LastModified
            {
                get => _lastModified.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
                set => _lastModified = value;
            }
            // ReSharper disable once UnusedAutoPropertyAccessor.Global
            public string BatchId { get; set; }
		}
	}

	[UsedImplicitly]
	public class BatchRow
	{
        private DateTime _dateCreated;
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string Name { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        public DateTime DateCreated
        {
            get => _dateCreated.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
            set => _dateCreated = value;
        }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        public string CreatedByLoginName { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string OwnerLoginName { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string Id { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool IsDefault { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string SearchTerm { get; set; }
        public string BatchId { get; set; }
    }
}