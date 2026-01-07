using System.Collections.Generic;

using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Model;

using Tract = SuitSystem.Core.Domain.Tract;

namespace SuitSystem.Core.Xpertdoc.Converters
{

	[UsedImplicitly]
	public sealed class ConvertToCoPlaintiffTaxRecordSummaryModelForTemplatesList : RequestHandler<ConvertToCoPlaintiffTaxRecordSummaryModelForTemplatesList.Request,IList<CoPlaintiffTaxRecordSummaryModelForTemplates>>
	{
		
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IList<CoPlaintiffTaxRecordSummaryModelForTemplates>>
		{
			public IEnumerable<Tract> Tracts { get; }
			public DocumentType DocumentType { get; }
			public bool GroupByNameAndAmount { get; }

			public Request([NotNull] IEnumerable<Tract> tracts, DocumentType documentType, bool groupByNameAndAmount=true)
			{
				Tracts = tracts;
				DocumentType = documentType;
				GroupByNameAndAmount = groupByNameAndAmount;
			}
		}

		private static IList<CoPlaintiffTaxRecordSummaryModelForTemplates> ConterWithGrouping(IEnumerable<Tract> tracts, DocumentType documentType)
		{
			var plaintiffsTaxRecords = tracts
				.SelectMany(x => x.TractCoPlaintiffs)
				.Where(x => documentType.AddCoPlaintiffAmountSummary(x.CommonCoPlaintiff))
				.SelectMany(x => x.TractCoPlaintiffAmounts)
				.Select(x => new
					             {
						             TractCoPlaintiffAmount = x,
						             CoPlaintiffName = x.TractCoPlaintiff.CommonCoPlaintiff.Name
					             })
				.GroupBy(x => x.CoPlaintiffName)
				.Select(x => new CoPlaintiffTaxRecordSummaryModelForTemplates
					             {
						             Name = x.Key,
						             TotalAmountDue = x.Select(y => y.TractCoPlaintiffAmount).Sum(z => z.CurrentTotalDue).RoundUpToNearestPenny(),
						             TotalNextAmountDue = x.Select(y => y.TractCoPlaintiffAmount).Sum(z => z.NextTotalDue).RoundUpToNearestPenny(),
						             YearsDue = x.Select(y => y.TractCoPlaintiffAmount).Select(z => z.Year).ToArray().GroupNumbersAsText()
					             })
				.ToList();
			return plaintiffsTaxRecords;
		}


		public IList<CoPlaintiffTaxRecordSummaryModelForTemplates> ConvertWithoutGrouping(IEnumerable<Tract> source, DocumentType documentType)
		{
			var coPlaintiffAmountSummaries = source
				.SelectMany(x => x.TractCoPlaintiffs)
				.Where(x => documentType.AddCoPlaintiffAmountSummaryTotals(x.CommonCoPlaintiff))
				.SelectMany(x => x.TractCoPlaintiffAmounts)
				.GroupBy(x => x.TractCoPlaintiff.CommonCoPlaintiff.Name)
				.Select(GetCoPlaintiffTaxRecordSummaryModelForTemplates)
                .ToList();
			return coPlaintiffAmountSummaries;
		}

        private static CoPlaintiffTaxRecordSummaryModelForTemplates GetCoPlaintiffTaxRecordSummaryModelForTemplates(IGrouping<string, TractCoPlaintiffAmount> grouping)
        {
            return new CoPlaintiffTaxRecordSummaryModelForTemplates
            {
                Name = grouping.Key,
                TotalAmountDue = grouping.Sum(y => y.CurrentTotalDue),
                TotalNextAmountDue = grouping.Sum(y => y.NextTotalDue),
                YearsDue = grouping.Select(y => y.Year).ToArray().GroupNumbersAsText()
            };
        }

        protected override IList<CoPlaintiffTaxRecordSummaryModelForTemplates> Handle(Request request)
		{
			if (request.GroupByNameAndAmount)
			{
				return ConterWithGrouping(request.Tracts, request.DocumentType);
			}

			return ConvertWithoutGrouping(request.Tracts, request.DocumentType);
		}
	}
}