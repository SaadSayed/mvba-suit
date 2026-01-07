using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Common.Xpertdoc.Model.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Xpertdoc.Converters;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[UsedImplicitly]
	public sealed class ConvertToWorksheet : RequestHandler<ConvertToWorksheet.Request, WorkSheet>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToWorksheet(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]
		public sealed class Request : IRequest<WorkSheet>
		{
			public PropertyAccount PropertyAccount { get; }
			public EnterprisePropertyAccount EnterprisePropertyAccount { get; }
			public IList<TaxRecord> TaxRecords { get; }
			public WorksheetFormData FormData { get; }

			public Request([NotNull] EnterprisePropertyAccount enterprisePropertyAccount, [CanBeNull] IList<TaxRecord> taxRecords, [NotNull] WorksheetFormData formData)
			{
				EnterprisePropertyAccount = enterprisePropertyAccount;
				TaxRecords = taxRecords;
				FormData = formData;
			}

			public Request([NotNull] PropertyAccount propertyAccount, [CanBeNull] IList<TaxRecord> taxRecords, [NotNull] WorksheetFormData formData)
			{
				PropertyAccount = propertyAccount;
				TaxRecords = taxRecords;
				FormData = formData;
			}
		}

		private WorkSheet Convert(EnterprisePropertyAccount propertyAccount, IList<TaxRecord> taxRecords, [NotNull] WorksheetFormData formData)
		{
			var jurisdiction = _mediator.GetJurisdiction(propertyAccount.JurisdictionKey);
			var propertyType = PropertyAccountType.GetFor(propertyAccount.PropertyType);
			var includeSuitFees = !propertyAccount.GetSuitCauseNumber().IsNullOrEmpty(true);
			var judgmentDate = propertyAccount.GetJudgmentDate();
			var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
			subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);

			var convertedTaxRecords = (taxRecords ?? Array.Empty<TaxRecord>())
				.Select(x => _mediator.Send(new ConvertTaxRecordToCalculatedTaxRecordModel.Request(x, includeSuitFees, formData.CalculationDate, judgmentDate, propertyType, subjurisdictionCache)).Result)
				.Where(x => x.Subjurisdiction.Active && x.Subjurisdiction.IsSelectForProcessing)
				.ToList();
			if (!convertedTaxRecords.Any())
			{
				convertedTaxRecords.Add(new CalculatedTaxRecordModel());
			}

			var propertyAccountHolds = propertyAccount.Holds.ToNonNull();
			var allHolds = _mediator.GetUserSelectableHoldsInDisplayOrder().ToList();
			var holdKeyToName = allHolds.ToDictionary(x => x.Key, x => x.Name);
            // ReSharper disable UseObjectOrCollectionInitializer
            var workSheet = new WorkSheet();
            workSheet.AccountNumber = propertyAccount.MaskedAccountNumber(jurisdiction);
			workSheet.BankruptcyNumber = propertyAccount.GetBankruptcyCaseNumber();
			workSheet.CalculationMonth = formData.CalculationDate.Date.DisplayAs_09_1976();
			workSheet.Comments = propertyAccount.MostRecentCommentHistoryRecord().ConvertIfNotNull(x => x.Description, "");
			workSheet.DeedReference = "";
			workSheet.GeoNumber = propertyAccount.MaskedGeoNumber(jurisdiction);
			workSheet.HasHolds = propertyAccountHolds.Any(y => y.HoldKey != "None");
			workSheet.HasJudgment = judgmentDate.HasValue;
			workSheet.HoldsInformation = string.Join(", ", propertyAccountHolds.Select(x => holdKeyToName[x.HoldKey]).ToArray());
			workSheet.JudgmentDate = judgmentDate;
			workSheet.JurisdictionName = jurisdiction.ConvertIfNotNull(x => x.ContractLongName, "");
			workSheet.LegalDescription = propertyAccount.LegalDescription;
			workSheet.OwnerAddressLabel = propertyAccount.CurrentOwner.Address
				.ConvertIfNotNull(x => _mediator.Send(new ConvertToAddressLabel.Request(propertyAccount.CurrentOwner?.Name, x)).Result
						.ToLetterAddress(),
					"");
			workSheet.Pages = ConvertToTaxRecordPageList(new TaxRecordPager(convertedTaxRecords));
			workSheet.ReturnIndicator = ReturnIndicatorType.WithoutDate.GetDisplayText(propertyAccount);
			workSheet.SitusAddress = propertyAccount.GetSitusAddress().ConvertIfNotNull(x => _mediator.Send(new ConvertToContactDetails.Request(x)).Result.FormatUsingSeparator(","), "");
			workSheet.SuitNumber = propertyAccount.GetSuitCauseNumber();
			workSheet.TotalAmountDue = convertedTaxRecords.Sum(x => x.TotalDue).RoundUpToNearestPenny();
			workSheet.UserInitials = formData.RequestedByUser.Initials ?? "";
			workSheet.WorkSheetDate = _mediator.CurrentDateTime();

			workSheet.TotalPages = workSheet.Pages.Count;
            // ReSharper restore UseObjectOrCollectionInitializer

			if (workSheet.Pages.Any())
			{
				workSheet.Pages.Last().AddPageBreak = false;
			}
			return workSheet;
		}

		private WorkSheet Convert(PropertyAccount propertyAccount, IList<TaxRecord> taxRecords, [NotNull] WorksheetFormData formData)
		{
			var jurisdiction = _mediator.GetJurisdiction(propertyAccount.JurisdictionKey);
			var taxRecordCopy = (taxRecords ?? Array.Empty<TaxRecord>()).ToArray();
			var propertyType = PropertyAccountType.GetFor(propertyAccount.PropertyType);
			var includeSuitFees = !propertyAccount.GetSuitCauseNumber().IsNullOrEmpty(true);
			var judgmentDate = propertyAccount.GetJudgmentDate();
			var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
			subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);

			var convertedTaxRecords = taxRecordCopy
				.Select(x => _mediator.Send(new ConvertTaxRecordToCalculatedTaxRecordModel.Request(x, includeSuitFees, formData.CalculationDate, judgmentDate, propertyType, subjurisdictionCache)).Result)
				.Where(x => x.Subjurisdiction.Active && x.Subjurisdiction.IsSelectForProcessing)
				.ToArray();
			var allHolds = _mediator.GetUserSelectableHoldsInDisplayOrder().ToList();
			var holdKeyToName = allHolds.ToDictionary(x => x.Key, x => x.Name);
			var workSheet = new WorkSheet
			{
				AccountNumber = propertyAccount.MaskedAccountNumber(jurisdiction),
				BankruptcyNumber = propertyAccount.GetBankruptcyCaseNumber(),
				CalculationMonth = _mediator.CurrentDateTime().DisplayAs_09_1976(),
				Comments = propertyAccount.MostRecentCommentHistoryRecord().ConvertIfNotNull(x => x.Description, ""),
				DeedReference = "",
				GeoNumber = propertyAccount.MaskedGeoNumber(jurisdiction),
				HasHolds = !propertyAccount.Holds.IsNullOrEmpty() && propertyAccount.Holds.Any(y => y.HoldKey != "None"),
				HasJudgment = judgmentDate.HasValue,
				HoldsInformation = string.Join(", ", propertyAccount.Holds.Select(x => holdKeyToName[x.HoldKey]).ToArray()),
				JudgmentDate = judgmentDate,
				JurisdictionName = jurisdiction.ConvertIfNotNull(x => x.ContractLongName, ""),
				LegalDescription = propertyAccount.LegalDescription,
				OwnerAddressLabel = propertyAccount.MostRecentAddress()
					.ConvertIfNotNull(x => _mediator.Send(new ConvertToAddressLabel.Request(propertyAccount.MostRecentOwner()?.Name, x)).Result
							.ToLetterAddress(),
						""),
				Pages = ConvertToTaxRecordPageList(new TaxRecordPager(convertedTaxRecords)),
				ReturnIndicator = ReturnIndicatorType.WithoutDate.GetDisplayText(propertyAccount),
				SitusAddress = propertyAccount.GetSitusAddress().ConvertIfNotNull(x => _mediator.Send(new ConvertToContactDetails.Request(x)).Result.FormatUsingSeparator(","), ""),
				SuitNumber = propertyAccount.GetSuitCauseNumber(),
				TotalAmountDue = convertedTaxRecords.Sum(x => x.TotalDue).RoundUpToNearestPenny(),
				UserInitials = formData.RequestedByUser.Initials ?? "",
				WorkSheetDate = _mediator.CurrentDateTime()
			};

			workSheet.TotalPages = workSheet.Pages.Count;
			if (workSheet.Pages.Any())
			{
				workSheet.Pages.Last().AddPageBreak = false;
			}
			return workSheet;
		}

		private static List<TaxRecordPage> ConvertToTaxRecordPageList(TaxRecordPager source)
		{
			var taxRecordPages = new List<TaxRecordPage>();
			var pageNumber = 1;
			foreach (var setOfYears in source.PagedYears)
			{
				var pages = ConvertToTaxRecordSpannedPage(setOfYears, source, pageNumber);
				taxRecordPages.AddRange(pages);
				pageNumber += pages.Count;
			}

			if (taxRecordPages.Any())
			{
				taxRecordPages.First().IsFirstPage = true;
				taxRecordPages.Last().AddPageBreak = false;
			}
			return taxRecordPages;
		}

		private static List<TaxRecordPage> ConvertToTaxRecordSpannedPage(IEnumerable<int> setOfYears, TaxRecordPager taxRecordPager, int pageNumber)
		{
			var subjurisdictionSets = taxRecordPager.PagedSubjurisdictionNames;
			var rowPages = subjurisdictionSets
				.Select(subjurisdictionSet => ConvertToTaxRecordPage(setOfYears, subjurisdictionSet, taxRecordPager, pageNumber++))
				.ToList();

			foreach (var yearRowGroup in rowPages.SelectMany(x => x.TaxRecordItems).GroupBy(x => x.TaxYear))
			{
				var yearRowTotal = yearRowGroup.SelectMany(x => x.Taxes).Select(x => x ?? 0m).Sum().RoundUpToNearestPenny();
				foreach (var taxRecordPage in yearRowGroup)
				{
					taxRecordPage.Total = yearRowTotal;
				}
			}
			return rowPages;
		}

		private static TaxRecordPage ConvertToTaxRecordPage(IEnumerable<int> setOfYears, List<string> subjurisdictionSet, TaxRecordPager taxRecordPager, int pageNumber)
		{
			var taxRecordPage = new TaxRecordPage
			{
				Subjurisdictions = subjurisdictionSet,
				PageNumber = pageNumber
			};

			foreach (var year in setOfYears)
			{
				var row = new TaxRecordPageRow
				{
					TaxYear = year
				};
				foreach (var subjurisdiction in subjurisdictionSet)
				{
					var taxRecord = taxRecordPager[subjurisdiction, year];
					row.Taxes.Add(taxRecord.BaseTax > 0 ? taxRecord.BaseTax : (decimal?)null);
				}
				taxRecordPage.TaxRecordItems.Add(row);
			}
			return taxRecordPage;
		}


		protected override WorkSheet Handle(Request request)
		{
			if (!(request.EnterprisePropertyAccount is null))
			{
				return Convert(request.EnterprisePropertyAccount, request.TaxRecords, request.FormData);
			}

			return Convert(request.PropertyAccount, request.TaxRecords, request.FormData);
		}
	}
}