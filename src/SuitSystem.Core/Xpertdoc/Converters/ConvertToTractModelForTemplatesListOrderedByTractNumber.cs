using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Collections;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Common.Xpertdoc.Model.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.TaxCalculation;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToTractModelForTemplatesListOrderedByTractNumber : RequestHandler<ConvertToTractModelForTemplatesListOrderedByTractNumber.Request, System.Collections.Generic.IReadOnlyList<TractModelForTemplates>>
	{
		private readonly Dictionary<int, Dictionary<TaxRecordSource, Dictionary<int?, TractModelForTemplates>>> _convertedTractCache;
		private readonly IMediator _mediator;

		[DebuggerStepThrough]
		public ConvertToTractModelForTemplatesListOrderedByTractNumber(
			IMediator mediator)
		{
			_mediator = mediator;
			_convertedTractCache = new Dictionary<int, Dictionary<TaxRecordSource, Dictionary<int?, TractModelForTemplates>>>();
		}

		private IEnumerable<TractModelForTemplates> Convert(System.Collections.Generic.IReadOnlyList<Tract> source, TaxRecordSource taxRecordSource, int? taxYearToBeExcluded, DocumentType documentType)
		{
            return source
				.Select(x => GetOrCreate(x, x.Id))
				.Where(x => !string.IsNullOrEmpty(x.YearsDue))
				.Memoize();

            TractModelForTemplates GetOrCreate(Tract domainTract, int id)
            {
                if (!_convertedTractCache.TryGetValue(id, out var level1))
                {
                    level1 = new Dictionary<TaxRecordSource, Dictionary<int?, TractModelForTemplates>>();
                    _convertedTractCache.Add(id, level1);
                }

                if (!level1.TryGetValue(taxRecordSource, out var level2))
                {
                    level2 = new Dictionary<int?, TractModelForTemplates>();
                    level1.Add(taxRecordSource, level2);
                }

                var excludeKey = taxYearToBeExcluded ?? -1;
                if (!level2.TryGetValue(excludeKey, out var tract))
                {
                    tract = Convert(domainTract, documentType == DocumentType.Judgment, taxRecordSource, taxYearToBeExcluded, documentType == DocumentType.PleaOfIntervention ? documentType : null);
                    level2.Add(excludeKey, tract);
                }

                return tract;
            }
        }

		private IEnumerable<TractModelForTemplates> Convert(System.Collections.Generic.IReadOnlyList<Tract> source, int? taxYearToBeExcluded, bool includeTractWithZeroAmounts, TaxRecordSource taxRecordSource, DocumentType documentType)
		{
			var intervenors = source.Any() ? source.First().Case.Intervenors : new ReadOnlyList<Party>(new List<Party>());
			return source.Select(x => Convert(x, _mediator.Send(new FilterTaxRecordsForDocument.Request(TractPropertyAccountFilter.Active.GetFrom(x)
			                                      .SelectMany(y => taxRecordSource.GetTaxRecords(y)).ToList(), taxYearToBeExcluded, intervenors, documentType)).Result))
			             .Where(x => includeTractWithZeroAmounts || !string.IsNullOrEmpty(x.YearsDue));
		}

		private IEnumerable<TractModelForTemplates> Convert(System.Collections.Generic.IReadOnlyList<Tract> source, bool displayIntervenorTaxes, TaxRecordSource taxRecordSource, int? taxYearToBeExcluded, DocumentType documentType = null)
		{
			return source.Select(x => Convert(x, displayIntervenorTaxes, taxRecordSource, taxYearToBeExcluded, documentType))
			             .Where(x => !string.IsNullOrEmpty(x.YearsDue) || x.IntervenorTaxSummaries.Any());
		}

		private TractModelForTemplates Convert(Tract source, bool displayIntervenorTaxes, TaxRecordSource taxRecordSource, int? taxYearToBeExcluded, DocumentType documentType = null)
		{
			var intervenors = source.Case.Intervenors;
			var taxRecordsByAccount = TractPropertyAccountFilter.Active.GetFrom(source)
			                                .Select(x => new
				                             {
					                             x.AccountNumber,
					                             TaxRecords = _mediator.Send(new FilterTaxRecordsForDocument.Request(taxRecordSource.GetTaxRecords(x).ToList(), taxYearToBeExcluded, intervenors, documentType)).Result.ToList()
				                             })
                                            .ToList();
			var tractPropertyAccounts = taxRecordsByAccount
				.Select(x => new PropertyAccountModelForTemplates
				 {
					 AccountNumber = x.AccountNumber,
					 TaxRecordSummaries = _mediator.Send(new ConvertToPlaintiffTaxRecordSummaryModelForTemplatesList.Request(x.TaxRecords)).Result
				 })
                .ToList();

			var taxRecords = taxRecordsByAccount.SelectMany(x => x.TaxRecords).ToList();
			var tract = Convert(source, taxRecords);
			tract.PropertyAccounts = tractPropertyAccounts;

			tract.TaxRecordSummaries = _mediator.Send(new ConvertToPlaintiffTaxRecordSummaryModelForTemplatesList.Request(taxRecords)).Result;
			var intervenorTaxSummaries = source.NonMvbaClients
			                                   .Select(x => _mediator.Send(new ConvertToTaxRecordSummaryModelForTemplates.Request(x)).Result)
			                                   .ToList();
			tract.IntervenorTaxSummaries = intervenorTaxSummaries;
			tract.AllIntervenorsHaveTaxesDue = true; // default to true
			if (displayIntervenorTaxes)
			{
				if (tract.IntervenorTaxSummaries.Any())
				{
					tract.AllIntervenorsHaveTaxesDue = tract.IntervenorTaxSummaries.All(x => !x.AmountNotProvided);
				}
			}

			if (!(documentType is null))
			{
				source.TractCoPlaintiffs.Where(x => documentType.AddCoPlaintiffAmountSummary(x.CommonCoPlaintiff)).ForEach(x => tract.CoPlaintiffAmountSummaries.Add(new PlaintiffTaxRecordSummaryModelForTemplates
					                                                                                                                                                     {
						                                                                                                                                                     Name = x.CommonCoPlaintiff.Name,
						                                                                                                                                                     TotalAmountDue = x.TractCoPlaintiffAmounts.Sum(tractCoPlaintiffAmount => tractCoPlaintiffAmount.CurrentTotalDue).RoundUpToNearestPenny(),
						                                                                                                                                                     TotalNextAmountDue = x.TractCoPlaintiffAmounts.Sum(tractCoPlaintiffAmount => tractCoPlaintiffAmount.NextTotalDue).RoundUpToNearestPenny(),
						                                                                                                                                                     YearsDue = x.TractCoPlaintiffAmounts.Select(tractCoPlaintiffAmount => tractCoPlaintiffAmount.Year).ToArray().GroupNumbersAsText()
					                                                                                                                                                     }));
				tract.DisplayCoPlaintiffAmounts = tract.CoPlaintiffAmountSummaries.Any();
			}

			var taxRecordsForActiveSubjurisdictions = taxRecords.Where(x => x.Subjurisdiction?.ContractStatus.IsActive == true).ToList();
			tract.TotalDue = taxRecordsForActiveSubjurisdictions.Sum(x => x.CalculatedAmounts.CurrentMonth.TotalDue);
			tract.TotalDueNext = taxRecordsForActiveSubjurisdictions.Sum(x => x.CalculatedAmounts.NextMonth.TotalDue);
			if (displayIntervenorTaxes)
			{
				tract.TotalDue = tract.TotalDue + intervenorTaxSummaries.Sum(x => x.TotalAmountDue);
				tract.TotalDueNext = tract.TotalDueNext + intervenorTaxSummaries.Sum(x => x.TotalAmountDue);
			}
			if (tract.DisplayCoPlaintiffAmounts)
			{
				tract.TotalDue = tract.TotalDue + tract.CoPlaintiffAmountSummaries.Sum(x => x.TotalAmountDue);
				tract.TotalDueNext = tract.TotalDueNext + tract.CoPlaintiffAmountSummaries.Sum(x => x.TotalNextAmountDue);
			}

			if (displayIntervenorTaxes && !tract.AllIntervenorsHaveTaxesDue)
			{
				tract.TotalDue = null;
				tract.TotalDueNext = null;
			}
			return tract;
		}

		private TractModelForTemplates Convert(Tract source, IEnumerable<IConvertibleToTaxRecordDto> taxRecords)
		{
			var taxRecordsByAccount = TractPropertyAccountFilter.Active.GetFrom(source)
			                                .Select(x => new
				                             {
					                             x.AccountNumber,
					                             TaxRecords = taxRecords.ToList()
				                             })
                                            .ToList();
			var tractPropertyAccounts = taxRecordsByAccount
				.Select(x => new PropertyAccountModelForTemplates
				 {
					 AccountNumber = x.AccountNumber,
					 TaxRecordSummaries = _mediator.Send(new ConvertToPlaintiffTaxRecordSummaryModelForTemplatesList.Request(x.TaxRecords)).Result
				 })
                .ToList();

			var tract = new TractModelForTemplates
				            {
					            PropertyAccounts = tractPropertyAccounts,
					            AccountNumber = source.AccountNumber,
					            AssessedName = source.AssessedName,
					            DeedReference = source.DeedReference,
					            MarketValue = source.MarketValue,
								PropertyAccountNumbers = TractPropertyAccountFilter.Active.GetFrom(source).Select(x => x.AccountNumber).Distinct().ToList(),
					            SitusAddress = _mediator.ToContactDetails(source.SitusAddress).FormatUsingSeparator(", "),
					            Description = source.LegalDescription,
					            TractNumber = source.DisplayOrderNumber,
					            PlaintiffStyling = source.Case.PlaintiffStyling,
					            DefendantStyling = source.Case.DefendantStyling,
					            CauseNumber = source.Case.GetCaseNumber(),
					            YearsDue = taxRecords.Select(x => x.TaxYear).ToArray().GroupNumbersAsText()
				            };

			return tract;
		}

		protected override System.Collections.Generic.IReadOnlyList<TractModelForTemplates> Handle(Request request)
		{
			switch (request.typeId)
			{
				case 1:
					return Convert(request.Source, request.TaxRecordSource, request.TaxYearToBeExcluded, request.DocumentType)
						.OrderBy(x=>x.TractNumber)
						.ToList();
				case 2:
					return Convert(request.Source, request.DisplayIntervenorTaxes, request.TaxRecordSource, request.TaxYearToBeExcluded, request.DocumentType)
						.OrderBy(x => x.TractNumber)
						.ToList();
				case 3:
					return Convert(request.Source, request.TaxYearToBeExcluded, request.IncludeTractWithZeroAmounts, request.TaxRecordSource, request.DocumentType)
						.OrderBy(x => x.TractNumber)
						.ToList();
				default:
					throw new NotImplementedException("Don't know how to convert this combination to IEnumerable<" + nameof(TractModelForTemplates) + ">");
			}
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<System.Collections.Generic.IReadOnlyList<TractModelForTemplates>>
        {
            [NotNull]
            public System.Collections.Generic.IReadOnlyList<Tract> Source { get; }
            public bool DisplayIntervenorTaxes { get; }
            [NotNull]
            public TaxRecordSource TaxRecordSource { get; }
            public int? TaxYearToBeExcluded { get; }
            public bool IncludeTractWithZeroAmounts { get; }
            public DocumentType DocumentType { get; }

            public readonly int typeId;
            public Request([NotNull] System.Collections.Generic.IReadOnlyList<Tract> source, [NotNull] TaxRecordSource taxRecordSource, int? taxYearToBeExcluded, DocumentType documentType)
            {
                Source = source;
                TaxRecordSource = taxRecordSource;
                TaxYearToBeExcluded = taxYearToBeExcluded;
                DocumentType = documentType;
                typeId = 1;
            }

            public Request([NotNull] System.Collections.Generic.IReadOnlyList<Tract> source, bool displayIntervenorTaxes, [NotNull] TaxRecordSource taxRecordSource, int? taxYearToBeExcluded, [CanBeNull] DocumentType documentType = null)
            {
                Source = source;
                DisplayIntervenorTaxes = displayIntervenorTaxes;
                TaxRecordSource = taxRecordSource;
                TaxYearToBeExcluded = taxYearToBeExcluded;
                DocumentType = documentType;
                typeId = 2;
            }

            public Request([NotNull] System.Collections.Generic.IReadOnlyList<Tract> source, int? taxYearToBeExcluded, bool includeTractWithZeroAmounts, [NotNull] TaxRecordSource taxRecordSource, DocumentType documentType)
            {
                Source = source;
                TaxYearToBeExcluded = taxYearToBeExcluded;
                IncludeTractWithZeroAmounts = includeTractWithZeroAmounts;
                TaxRecordSource = taxRecordSource;
                DocumentType = documentType;
                typeId = 3;
            }
        }
    }
}