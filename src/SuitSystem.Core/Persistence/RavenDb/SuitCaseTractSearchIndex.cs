using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence.RavenDb
{
	public class SuitCaseTractSearchIndex : AbstractIndexCreationTask<RavenSuitCaseTract, SuitCaseTractSearchIndex.SuitCaseTractSearchFields>
	{
		public SuitCaseTractSearchIndex()
		{
			Map = tracts =>
				from tract in tracts
				select new SuitCaseTractSearchFields
				{
					TractId = tract.TractId,
					SuitCaseId = tract.SuitCaseId,
					TractAccountNumbers = tract.TractAccountNumbers,
					TractAssessedNames = tract.TractAssessedNames,
					TractPropertyAccountAccountNumbers = tract.TractPropertyAccountAccountNumbers,
					Inactive = tract.Inactive,
					JurisdictionKeys = tract.PropertyAccounts.Select(x=>x.JurisdictionKey).ToList()
				};
			Analyzers = new Dictionary<Expression<Func<SuitCaseTractSearchFields, object>>, string>
			{
				// see: http://ravendb.net/docs/client-api/querying/static-indexes/configuring-index-options
				{ x => x.TractAccountNumbers, "Lucene.Net.Analysis.Standard.StandardAnalyzer" },
				{ x => x.TractAssessedNames, "Lucene.Net.Analysis.Standard.StandardAnalyzer" },
				{ x => x.TractPropertyAccountAccountNumbers, "Lucene.Net.Analysis.Standard.StandardAnalyzer" },
			};
		}

		public class SuitCaseTractSearchFields
		{
			// ReSharper disable once UnusedAutoPropertyAccessor.Global
			public int TractId { get; set; }
			// ReSharper disable once UnusedAutoPropertyAccessor.Global
			public int SuitCaseId { get; set; }
			public string TractPropertyAccountAccountNumbers { get; set; }
			public string TractAccountNumbers { get; set; }
			public string TractAssessedNames { get; set; }
			// ReSharper disable once UnusedAutoPropertyAccessor.Global
			public bool Inactive { get; set; }
			// ReSharper disable once UnusedAutoPropertyAccessor.Global
			public IList<string> JurisdictionKeys { get; set; }
		}
	}
}