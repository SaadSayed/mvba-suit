using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence.RavenDb
{
	public class ReferenceFirmLocationSearchIndex : AbstractIndexCreationTask<RavenReferenceFirmLocation, ReferenceFirmLocationSearchIndex.ReferenceFirmLocationSearchIndexSearchFields>
	{
		public ReferenceFirmLocationSearchIndex()
		{
			Map = locations =>
				from location in locations
				select new ReferenceFirmLocationSearchIndexSearchFields
				{
					ControlNumber = location.ControlNumber,
					ReferenceFirmControlNumber = location.ReferenceFirmControlNumber,
					LocationName = location.LocationName
				};


			Analyzers = new Dictionary<Expression<Func<ReferenceFirmLocationSearchIndexSearchFields, object>>, string>
			{
				// see: http://ravendb.net/docs/client-api/querying/static-indexes/configuring-index-options
				{ x => x.LocationName, "Lucene.Net.Analysis.Standard.StandardAnalyzer" },
			};

			Index(x => x.ControlNumber, FieldIndexing.Exact);
			Index(x => x.ReferenceFirmControlNumber, FieldIndexing.Exact);
			Index(x => x.LocationName, FieldIndexing.Search);
		}

		/// <summary>
		/// do not add fields unless they are directly used in querying the index.
		/// report/display data should come from the original RavenLitigationCaseDefendant
		/// the goal is to keep the index small
		/// </summary>
		public class ReferenceFirmLocationSearchIndexSearchFields
		{
			public string ControlNumber { get; set; }
			public string ReferenceFirmControlNumber { get; set; }
			public string LocationName { get; set; }
		}
	}
}