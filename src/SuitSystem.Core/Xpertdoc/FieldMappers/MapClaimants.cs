using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
    [UsedImplicitly]
    public sealed class MapClaimants : NotificationHandler<MapTemplateDataRequest>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MapClaimants(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
        {
            Map(t, templateData, selectedData);
        }

        private void Map(IHaveClaimants t, TemplateData.TemplateData templateData, SelectedData selectedData)
        {
            var claimants = selectedData.Claimants;
            var jurisdictions = claimants.Select(x => x.Jurisdiction).Distinct();
            var bankruptcyPropertyAccounts = selectedData.ClaimantTracts
                .Where(x => !x.Inactive)
                .SelectMany(x => x.BankruptcyPropertyAccounts)
                .Where(x => jurisdictions.Contains(x.Jurisdiction)).ToList();

            var taxYears = bankruptcyPropertyAccounts
                .Select(x => selectedData.DocumentType.TaxRecordSource.GetBankruptcyTaxRecords(selectedData, x))
                .Where(x => !(x is null || !x.Any()))
// ReSharper disable once PossibleMultipleEnumeration
                .SelectMany(x => x)
                .Where(x => !x.IsEstimate)
                .Select(x => x.TaxYear)
                .ToList();
            foreach (var propertyAccount in bankruptcyPropertyAccounts)
            {
                _mediator.Send(new UpdateBankruptcyTaxRecordCurrentTotalDues.Request(propertyAccount)).Wait();
            }

            var bankruptcyClaimTaxRecordsList = bankruptcyPropertyAccounts
                .Select(x => selectedData.DocumentType.TaxRecordSource.GetBankruptcyTaxRecords(selectedData, x))
                .Where(x => !(x is null || !x.Any()))
                .ToList();
// ReSharper disable once PossibleMultipleEnumeration
            var bankruptcyClaimTaxRecords = bankruptcyClaimTaxRecordsList.SelectMany(x => x).ToList();

            t.Claimants = new ClaimantsModelForTemplates
            {
                Names = claimants.Select(x => x.Name).ToList(),
                ClaimAmount = bankruptcyClaimTaxRecords.Sum(x => x.CurrentTotalDue).FormatAsDollarValue(),
                HasMultipleTaxYears = taxYears.Count > 1,
                PropertyAccountNumbers = bankruptcyPropertyAccounts
                    .Select(x => x.AccountNumber)
                    .Distinct().ToList(),
                PropertyTypes = bankruptcyPropertyAccounts
                    .Select(x => x.BankruptcyTract)
                    .Distinct()
                    .Select(x => x.AccountType)
                    .Distinct()
                    .Select(GetDescription).ToList()
                    .CombineAsEnglishSentence()
            };
            if (selectedData.DocumentType == DocumentType.ObjectionToPlanChapter12And13)
            {
                t.Claimants.TaxYears = taxYears.Any() ? taxYears.GroupNumbersAsTextLong() : null;
            }
            else
            {
                t.Claimants.TaxYears = taxYears.Any() ? taxYears.GroupNumbersAsText() : "____";
            }

            var estimatedTaxes = bankruptcyPropertyAccounts
                .SelectMany(x => x.BankruptcyTaxRecords)
                .Where(x => x.IsEstimate)
                .ToList();
            t.HasEstimatedTaxes = estimatedTaxes.Any();
            t.EstimatedTaxYear = estimatedTaxes.Select(x => x.TaxYear).ToArray().GroupNumbersAsText();
            t.EstimatedTaxTotal = estimatedTaxes.Sum(x => x.CurrentTotalDue).FormatAsDollarValue();
            t.IncludeAdequateProtectionLanguage = templateData.IncludeAdequateProtectionLanguage;
        }

        public static string GetDescription([CanBeNull] PropertyAccountType accountType)
        {
            return accountType == PropertyAccountType.Oil
                ? "minerals"
                : $"{(accountType == PropertyAccountType.Other ? "___________" : accountType.OrDefault().Description.ToLower())} property";
        }

        private static bool IsMatch(object target)
        {
            return target is IHaveClaimants;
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