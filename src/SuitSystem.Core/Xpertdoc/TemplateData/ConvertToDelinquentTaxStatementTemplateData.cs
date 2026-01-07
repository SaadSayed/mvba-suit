using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Common.Xpertdoc.Model.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[UsedImplicitly]
	public sealed class ConvertToDelinquentTaxStatementTemplateData : RequestHandler<ConvertToDelinquentTaxStatementTemplateData.Request, DelinquentTaxStatementTemplateData>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToDelinquentTaxStatementTemplateData(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]
		public sealed class Request : IRequest<DelinquentTaxStatementTemplateData>
		{
			[NotNull]
			public IEnumerable<EnterprisePropertyAccount> EnterprisePropertyAccounts { get; }
			[NotNull]
			public DelinquentTaxStatementFormData DelinquentTaxStatementFormData { get; }

			public Request([NotNull] IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts, [NotNull] DelinquentTaxStatementFormData delinquentTaxStatementFormData)
			{
				EnterprisePropertyAccounts = enterprisePropertyAccounts;
				DelinquentTaxStatementFormData = delinquentTaxStatementFormData;
			}
		}

		private DelinquentTaxStatementTemplateData Convert(IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts, DelinquentTaxStatementFormData delinquentTaxStatementFormData)
		{
			var taxStatements = ConvertToTaxStatementList(enterprisePropertyAccounts, delinquentTaxStatementFormData);
			var firstTaxStatement = taxStatements.FirstOrDefault();
			return new DelinquentTaxStatementTemplateData
			{
				TaxStatements = taxStatements,
				Jurisdiction = firstTaxStatement?.JurisdictionName,
				DataLoadFileDate = firstTaxStatement?.DataloadFileDate.DisplayAs_9_23_1976()
			};
		}

		private IList<TaxStatement> ConvertToTaxStatementList(IEnumerable<EnterprisePropertyAccount> source, DelinquentTaxStatementFormData delinquentTaxStatementFormData)
		{
			var taxStatements = source
				.Select(x => ConvertToTaxStatement(x, delinquentTaxStatementFormData))
				.ToList();
			if (taxStatements.Any())
			{
				taxStatements.Last().AddPageBreak = false;
			}
			return taxStatements;
		}

		private TaxStatement ConvertToTaxStatement(EnterprisePropertyAccount propertyAccount, DelinquentTaxStatementFormData formData)
		{
			var jurisdiction = _mediator.GetJurisdiction(propertyAccount.JurisdictionKey);
			var branchOffice = jurisdiction.BranchOffice;
			IList<TaxRecord> records = propertyAccount.TaxRecords.ToArray(); // clone them so we don't modify the originals when calculating
			var propertyType = PropertyAccountType.GetFor(propertyAccount.PropertyType);
			var includeSuitFees = !propertyAccount.GetSuitCauseNumber().IsNullOrEmpty(true);
			var judgmentDate = propertyAccount.GetJudgmentDate();
			var calculationDate = formData.CalculationDate;
			var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
			subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);

			var currentTaxRecords = records
				.Select(x => _mediator.Send(new ConvertTaxRecordToCalculatedTaxRecordModel.Request(x, includeSuitFees, calculationDate, judgmentDate, propertyType, subjurisdictionCache)).Result)
				.Where(x => x.Subjurisdiction.Active && x.Subjurisdiction.IsSelectForProcessing)
				.ToArray();
			var nextCalculationDate = calculationDate.NextMonth;
			var nextDueDate = nextCalculationDate.Date;
			var nextTaxRecords = records
				.Select(x => _mediator.Send(new ConvertTaxRecordToCalculatedTaxRecordModel.Request(x, includeSuitFees, nextCalculationDate, judgmentDate, propertyType, subjurisdictionCache)).Result)
				.Where(x => x.Subjurisdiction.Active && x.Subjurisdiction.IsSelectForProcessing)
				.ToArray();

			var taxStatement = new TaxStatement
			{
				AccountNumber = propertyAccount.MaskedAccountNumber(jurisdiction),
				CurrentSubTotal = ConvertToTaxYearSubTotalModelForTemplates(currentTaxRecords, calculationDate.Date),
				GeoNumber = propertyAccount.MaskedGeoNumber(jurisdiction),
				JurisdictionContactDetails = _mediator.Send(new ConvertToContactDetails.Request(jurisdiction.MailingAddress, jurisdiction.Phone)).Result.ToLetterAddress(),
				JurisdictionName = jurisdiction.ContractLongName,
				DataloadFileDate = jurisdiction.DataLoadFileDate,
				LegalDescription = propertyAccount.LegalDescription,
				NextSubTotal = ConvertToTaxYearSubTotalModelForTemplates(nextTaxRecords, nextDueDate),
				OfficeContactDetails = _mediator.Send(new ConvertToContactDetails.Request(branchOffice?.MailingAddress, branchOffice?.PhoneNumber)).Result.ToLetterAddress(),
				OwnerAddressLabel = _mediator.Send(new ConvertToAddressLabel.Request(propertyAccount.OwnerName, propertyAccount.CurrentOwner.Address)).Result.ToLetterAddress(),
				SitusAddress = _mediator.Send(new ConvertToContactDetails.Request(propertyAccount.GetSitusAddress())).Result.FormatUsingSeparator(","),
				SuitNumber = propertyAccount.GetSuitCauseNumber(),
				TaxYearSubTotals = _mediator.Send(new ConvertToTaxYearSubTotalModelForTemplatesList.Request(currentTaxRecords)).Result
			};
			taxStatement.HasSuitNumber = !string.IsNullOrEmpty(taxStatement.SuitNumber);
			return taxStatement;
		}

		private static TaxYearSubTotalModelForTemplates ConvertToTaxYearSubTotalModelForTemplates(CalculatedTaxRecordModel[] source, DateTime dueDate)
		{
			if (!source.Any())
			{
				return new TaxYearSubTotalModelForTemplates
				{
					AttorneyFees = 0,
					BaseTax = 0,
					DueDate = dueDate,
					PenaltyAndInterest = 0,
					TotalAmountDue = 0
				};
			}
			var converted = source
				.Select(x => ConvertToTaxYearSubTotalModelForTemplates(x, dueDate))
				.ToList();
			return new TaxYearSubTotalModelForTemplates
			{
				AttorneyFees = converted.Sum(x => x.AttorneyFees).RoundUpToNearestPenny(),
				BaseTax = converted.Sum(x => x.BaseTax).RoundUpToNearestPenny(),
				DueDate = converted.Max(x => x.DueDate),
				PenaltyAndInterest = converted.Sum(x => x.PenaltyAndInterest).RoundUpToNearestPenny(),
				TotalAmountDue = converted.Sum(x => x.TotalAmountDue).RoundUpToNearestPenny()
			};
		}

		private static TaxYearSubTotalModelForTemplates ConvertToTaxYearSubTotalModelForTemplates(CalculatedTaxRecordModel source, DateTime dueDate)
		{
			var subTotal = new TaxYearSubTotalModelForTemplates
			{
				AttorneyFees = source.FeeDue,
				BaseTax = source.BaseTax,
				DueDate = dueDate,
				PenaltyAndInterest = source.PenaltyDue + source.InterestDue,
				TotalAmountDue = source.TotalDue
			};
			return subTotal;
		}

		protected override DelinquentTaxStatementTemplateData Handle(Request request)
		{
			return Convert(request.EnterprisePropertyAccounts, request.DelinquentTaxStatementFormData);
		}
	}
}