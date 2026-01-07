using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Models;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GetClaimantTractsAngular : RequestHandler<GetClaimantTractsAngular.Request, ClaimantTractAngularModel>
    {
        private static IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetClaimantTractsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private static ClaimantTractAngularModel GetTractModels(IReadOnlyCollection<Claimant> selectedClaimants, ICollection<string> claimTypes)
        {
            var claimantTractModel = new ClaimantTractAngularModel();
            if (!selectedClaimants.Any())
            {
                return claimantTractModel;
            }

            var bankruptcyCase = selectedClaimants.First().BankruptcyCase;
            var claimantJurisdictions = selectedClaimants.Select(x => x.Jurisdiction).Distinct().ToHashSet();
            var tracts = bankruptcyCase.ActiveTracts
                .Where(x => x.BankruptcyPropertyAccounts.Any(y => claimantJurisdictions.Contains(y.Jurisdiction)))
                .Distinct()
                .OrderBy(x => x.DisplayOrderNumber)
                .ToList();
            foreach (var tract in tracts)
            {
                _mediator.Send(new UpdateBankruptcyTaxRecordCurrentTotalDues.Request(tract)).Wait();
            }

            int? fileYear = null;
            if (bankruptcyCase.DateFiled.HasValue)
            {
                fileYear = bankruptcyCase.DateFiled.Value.Year;
            }

            if (fileYear.HasValue && claimTypes.Contains(BankruptcyClaimType.ProofOfClaim.Key))
            {
                foreach (var tract in tracts)
                {
                    if (tract.BankruptcyPropertyAccounts.SelectMany(x => x.BankruptcyTaxRecords).Any(x => x.TaxYear <= fileYear) && !tract.Inactive)
                    {
                        claimantTractModel.Tracts.Add(GetTractModel(tract, claimantJurisdictions));
                    }
                }
            }
            else if (fileYear.HasValue && claimTypes.Contains(BankruptcyClaimType.AdminExpenseClaim.Key))
            {
                foreach (var tract in tracts)
                {
                    if (tract.BankruptcyPropertyAccounts.SelectMany(x => x.BankruptcyTaxRecords).Any(x => x.TaxYear > fileYear) && !tract.Inactive)
                    {
                        claimantTractModel.Tracts.Add(GetTractModel(tract, claimantJurisdictions));
                    }
                }
            }
            else
            {
                claimantTractModel.Tracts = tracts
                    .Where(x => !x.Inactive)
                    .Distinct()
                    .OrderBy(x => x.DisplayOrderNumber)
                    .Select(x => GetTractModel(x, claimantJurisdictions))
                    .ToList();
            }

            return claimantTractModel;
        }

        private static ClaimantTractTractAngularModel GetTractModel(BankruptcyTract bankruptcyTract, ICollection<Jurisdiction> claimantJurisdictions)
        {
            var jurisdiction = bankruptcyTract.BankruptcyPropertyAccounts
                .Select(x => x.Jurisdiction)
                .Where(claimantJurisdictions.Contains)
                .Distinct()
                .Select(x => x.ContractSortName)
                .Join("/");
            var bankruptcyPropertyAccounts = bankruptcyTract.BankruptcyPropertyAccounts
                .Where(x => claimantJurisdictions.Contains(x.Jurisdiction))
                .ToList();
            var taxRecordsForSelectedJurisdictions = bankruptcyPropertyAccounts
                .SelectMany(x => x.BankruptcyTaxRecords)
                .ToList();
            var taxRecordBaseTax = taxRecordsForSelectedJurisdictions.Sum(x => x.BaseTax);
            var taxRecordTotalDue = taxRecordsForSelectedJurisdictions.Sum(x => x.CurrentTotalDue);
            var taxRecordYearsDue = taxRecordsForSelectedJurisdictions.Select(x => x.TaxYear).ToArray().GroupNumbersAsText();

            var claimTaxRecordsForSelectedJurisdictions = bankruptcyPropertyAccounts
                .SelectMany(x => x.BankruptcyClaimTaxRecords)
                .ToList();
            var claimBaseTax = claimTaxRecordsForSelectedJurisdictions.Sum(x => x.BaseTax);
            var claimTotalDue = claimTaxRecordsForSelectedJurisdictions.Sum(x => x.TotalDue);
            var claimYearsDue = claimTaxRecordsForSelectedJurisdictions.Select(x => x.TaxYear).ToArray().GroupNumbersAsText();

            return new ClaimantTractTractAngularModel
            {
                Id = bankruptcyTract.Id,
                Label = string.IsNullOrEmpty(bankruptcyTract.LegalDescription) ? $"{bankruptcyTract.AccountNumber} ({jurisdiction})" : $"{bankruptcyTract.AccountNumber}: {bankruptcyTract.LegalDescription} ({jurisdiction})",
                Selected = true,
                CaseBaseTax = taxRecordBaseTax.FormatAsDollarValue(),
                CaseTotalDue = taxRecordTotalDue.FormatAsDollarValue(),
                CaseYearsDue = taxRecordYearsDue,
                ClaimBaseTax = claimBaseTax.FormatAsDollarValue(),
                ClaimTotalDue = claimTotalDue.FormatAsDollarValue(),
                ClaimYearsDue = claimYearsDue
            };
        }

        protected override ClaimantTractAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ClaimantTractAngularModel
                {
                    Alert = alert
                };
            }

            var selectedClaimants = new List<Claimant>();
            foreach (var id in request.Claimants.Distinct())
            {
                var claimant = _mediator.GetClaimant(id); // checked
                selectedClaimants.Add(claimant);
            }
            return GetTractModels(selectedClaimants, request.ClaimTypes);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ClaimantTractAngularModel>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Claimant))]
            public IList<string> Claimants { get; set; } = new List<string>();
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyClaimType))]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ClaimTypes { get; set; } = new List<string>();
        }
    }
}