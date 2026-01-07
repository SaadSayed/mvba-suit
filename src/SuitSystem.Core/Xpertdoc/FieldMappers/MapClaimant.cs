using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapClaimant : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapClaimant(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHaveClaimant t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var claimant = selectedData.Claimant;
			if (claimant is null)
			{
				return;
			}

			var jurisdiction = claimant.Jurisdiction;
			var bankruptcyPropertyAccounts = selectedData.ClaimantTracts
				.Where(x => !x.Inactive)
				.OrderBy(x => x.DisplayOrderNumber)
				.SelectMany(x => x.BankruptcyPropertyAccounts)
				.Where(x => x.Jurisdiction == jurisdiction)
				.ToList();

			var bankruptcyClaimTaxRecordsList = bankruptcyPropertyAccounts
				.Select(x => selectedData.DocumentType.TaxRecordSource.GetBankruptcyTaxRecords(selectedData, x).ToList())
				.Where(x => x.Count != 0)
				.ToList();
// ReSharper disable once PossibleMultipleEnumeration
			var bankruptcyClaimTaxRecords = bankruptcyClaimTaxRecordsList.SelectMany(x => x).ToList();

// ReSharper disable once PossibleMultipleEnumeration
			var bankruptcyTaxClaims = bankruptcyClaimTaxRecordsList.Select(x => _mediator.Send(new ConvertToBankruptcyTaxClaimModelForTemplates.Request(x.First().BankruptcyPropertyAccount, x.ToList())).Result);
// ReSharper disable once UseObjectOrCollectionInitializer
			var claimant1 = new ClaimantModelForTemplates();
			claimant1.BankruptcyTaxClaims = bankruptcyTaxClaims.ToList();
			claimant1.ClaimAmount = bankruptcyClaimTaxRecords.Sum(x => x.CurrentTotalDue).FormatAsDollarValue();
			claimant1.Name = claimant.Name;
			claimant1.ContactDetails = _mediator.ToContactDetails(selectedData.DocumentType == DocumentType.ProofOfClaim && !(jurisdiction.PaymentAddressType is null) ? jurisdiction.PaymentAddressType.GetPaymentAddress(jurisdiction) : jurisdiction.MailingAddress);
			claimant1.IncludesInterestAndOtherCharges = bankruptcyClaimTaxRecords.Any(x => x.SuitFee > 0 || x.PenaltyDue > 0 || x.InterestDue > 0);
			claimant1.SuitNameAndCollectingFor = _mediator.Send(new BuildCollectingForDescriptionForDocument.Request(claimant)).Result;
			claimant1.BankruptcyTaxClaimSubTotals = _mediator.Send(new ConvertToSubTotalModelForTemplates.Request(bankruptcyClaimTaxRecords)).Result;
			claimant1.AccountNumbers = bankruptcyPropertyAccounts.Select(x => x.AccountNumber).ToList();
			claimant1.TaxYears = templateData.TaxYears ?? "";
			t.Claimant = claimant1;

			if (selectedData.DocumentType == DocumentType.ProofOfClaim)
            {
                t.Claimant.ContactDetails = _mediator.ToContactDetails(jurisdiction.PaymentAddressType is null ? jurisdiction.MailingAddress : jurisdiction.GetPaymentAddress());
            }

			t.Claimant.HasBankruptcyTaxClaims = claimant1.BankruptcyTaxClaims.Any();
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveClaimant;
		}

		protected override void Handle(MapTemplateDataRequest notification)
		{
			if (!IsMatch(notification.Target))
			{
				return;
			}

			MapTo(notification.Target, notification.TemplateData, notification.SelectedData);
		}
	}
}