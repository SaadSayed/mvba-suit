using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence.RavenDb
{
	public class ReferenceFirmSearchIndex : AbstractIndexCreationTask<RavenReferenceFirm, ReferenceFirmSearchIndex.ReferenceFirmSearchIndexSearchFields>
	{
		public ReferenceFirmSearchIndex()
		{
			Map = firms =>
				from firm in firms
				select new ReferenceFirmSearchIndexSearchFields
				{
					ControlNumber = firm.ControlNumber,
					Name = firm.Name,
					Inactive = firm.Inactive
				};


			Analyzers = new Dictionary<Expression<Func<ReferenceFirmSearchIndexSearchFields, object>>, string>
			{
				// see: http://ravendb.net/docs/client-api/querying/static-indexes/configuring-index-options
				{ x => x.Name, "Lucene.Net.Analysis.Standard.StandardAnalyzer" },
			};

			Index(x => x.ControlNumber, FieldIndexing.Exact);
			Index(x => x.Name, FieldIndexing.Search);
			Index(x => x.Inactive, FieldIndexing.Exact);
		}

		/// <summary>
		/// do not add fields unless they are directly used in querying the index.
		/// report/display data should come from the original RavenLitigationCaseDefendant
		/// the goal is to keep the index small
		/// </summary>
		public class ReferenceFirmSearchIndexSearchFields
		{
			public string ControlNumber { get; set; }
			public string Name { get; set; }
			public bool Inactive { get; set; }
		}
	}
}