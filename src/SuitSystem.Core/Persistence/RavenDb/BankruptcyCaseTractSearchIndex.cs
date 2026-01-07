using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

using JetBrains.Annotations;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence.RavenDb
{
	public class BankruptcyCaseTractSearchIndex : AbstractIndexCreationTask<RavenBankruptcyCaseTract, BankruptcyCaseTractSearchIndex.BankruptcyCaseTractSearchFields>
	{
		public BankruptcyCaseTractSearchIndex()
		{
			Map = tracts =>
				from tract in tracts
				select new BankruptcyCaseTractSearchFields
				{
					TractId = tract.TractId,
					BankruptcyCaseId = tract.BankruptcyCaseId,
					TractAccountNumbers = tract.TractAccountNumbers,
					TractAssessedNames = tract.TractAssessedNames,
					TractPropertyAccountAccountNumbers = tract.TractPropertyAccountAccountNumbers,
					Inactive = tract.Inactive,
					JurisdictionKeys = tract.PropertyAccounts.Select(x=>x.JurisdictionKey).ToList()
				};
			Analyzers = new Dictionary<Expression<Func<BankruptcyCaseTractSearchFields, object>>, string>
			{
				// see: http://ravendb.net/docs/client-api/querying/static-indexes/configuring-index-options
				{ x => x.TractAccountNumbers, "Lucene.Net.Analysis.Standard.StandardAnalyzer" },
				{ x => x.TractAssessedNames, "Lucene.Net.Analysis.Standard.StandardAnalyzer" },
				{ x => x.TractPropertyAccountAccountNumbers, "Lucene.Net.Analysis.Standard.StandardAnalyzer" },
			};
		}

		public class BankruptcyCaseTractSearchFields
		{
			// ReSharper disable once UnusedAutoPropertyAccessor.Global
			public int TractId { get; set; }
			// ReSharper disable once UnusedAutoPropertyAccessor.Global
			public int BankruptcyCaseId { get; set; }
            [NotNull]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string TractPropertyAccountAccountNumbers { get; set; } = null;
            [NotNull]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string TractAccountNumbers { get; set; } = null;
            [NotNull]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string TractAssessedNames { get; set; } = null;
			// ReSharper disable once UnusedAutoPropertyAccessor.Global
			public bool Inactive { get; set; }
            // ReSharper disable once UnusedAutoPropertyAccessor.Global
            [NotNull]
            public IList<string> JurisdictionKeys { get; set; } = new List<string>();
		}
	}
}