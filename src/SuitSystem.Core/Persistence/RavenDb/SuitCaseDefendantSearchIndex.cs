using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence.RavenDb
{
	public class SuitCaseDefendantSearchIndex : AbstractIndexCreationTask<RavenSuitCaseDefendant, SuitCaseDefendantSearchIndex.SuitCaseDefendantSearchFields>
	{
		public SuitCaseDefendantSearchIndex()
		{
			Map = defendants =>
				from defendant in defendants
				select new SuitCaseDefendantSearchFields
				{
					DefendantId = defendant.DefendantId,
					SuitCaseId = defendant.SuitCaseId,
					DefendantNamesAndAliases = defendant.DefendantNamesAndAliases,
					Inactive = defendant.Inactive,

				};
			Analyzers = new Dictionary<Expression<Func<SuitCaseDefendantSearchFields, object>>, string>
			{
				// see: http://ravendb.net/docs/client-api/querying/static-indexes/configuring-index-options
				{ x => x.DefendantNamesAndAliases, "Lucene.Net.Analysis.Standard.StandardAnalyzer" },
			};
		}

		public class SuitCaseDefendantSearchFields
		{
			// ReSharper disable once UnusedAutoPropertyAccessor.Global
			public int DefendantId { get; set; }
			// ReSharper disable once UnusedAutoPropertyAccessor.Global
			public int SuitCaseId { get; set; }
			public string DefendantNamesAndAliases { get; set; }
			// ReSharper disable once UnusedAutoPropertyAccessor.Global
			public bool Inactive { get; set; }
		}
	}
}