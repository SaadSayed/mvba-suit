using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToBankruptcyTractReactModel : RequestHandler<ConvertToBankruptcyTractReactModel.Request, BankruptcyTractReactModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToBankruptcyTractReactModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyTractReactModel Convert(BankruptcyTract bankruptcyTract)
        {
            var result = _mediator.Send(new ConvertToBankruptcyCaseTractModel2.Request(bankruptcyTract)).Result;
            var model = Convert(result);
            model.BaseTax = bankruptcyTract.BankruptcyPropertyAccounts
                .SelectMany(y => y.BankruptcyTaxRecords)
                .Sum(y => y.BaseTax)
                .ToString();
            model.Jurisdictions = bankruptcyTract.BankruptcyPropertyAccounts
                .Select(x => x.Jurisdiction).Distinct()
                .Select(x => new KeyAndDescriptionReactModel(x))
                .ToList();
            model.TotalTax = GetTotalTax(bankruptcyTract).ToString();
            model.DateOfLastClaim = GetLastDateOfClaim(bankruptcyTract);
            model.HasClaims = bankruptcyTract.BankruptcyPropertyAccounts.Any(x => x.BankruptcyClaims.Any());
            model.YearsDue = GetYearsDue(bankruptcyTract);
            return model;
        }

        private static string GetYearsDue(BankruptcyTract bankruptcyTract)
        {
            var bankruptcyTaxRecords = bankruptcyTract.BankruptcyPropertyAccounts.SelectMany(x => x.BankruptcyTaxRecords).Memoize();
            var taxYears = bankruptcyTaxRecords.Select(x => x.TaxYear).ToArray().GroupNumbersAsText();
            if (bankruptcyTaxRecords.Any(x => x.IsEstimate))
            {
                taxYears = $"{taxYears}*";
            }

            return taxYears;
        }

        private static string GetLastDateOfClaim(BankruptcyTract bankruptcyTract)
        {
            var claims = bankruptcyTract.BankruptcyPropertyAccounts
                .SelectMany(y => y.BankruptcyClaims)
                .Select(x => x.BankruptcyCaseEvent.CreateDate)
                .OrderByDescending(x => x)
                .ToList();
            if (!claims.Any())
            {
                return "";
            }

            return claims.First().ToIso8601String();
        }

        private decimal GetTotalTax(BankruptcyTract bankruptcyTract)
        {
            _mediator.Send(new UpdateBankruptcyTaxRecordCurrentTotalDues.Request(bankruptcyTract)).Wait();
            return bankruptcyTract.BankruptcyPropertyAccounts.Sum(x => x.CurrentTotalDue);
        }

        private BankruptcyTractReactModel Convert(BankruptcyCaseTractModel2 result)
        {
            var model = new BankruptcyTractReactModel
            {
                Id = result.Id.ToString(),
                AccountNumber = result.AccountNumber,
                AssessedName = result.AssessedName ?? "",
                BankruptcyClaims = result.BankruptcyClaims.Select(x=>x.ClaimId.ToString()).ToList(),
                BankruptcyCaseId = result.CaseId.ToString(),
                DisplayOrderNumber = result.DisplayOrderNumber.ToString(),
                IsActive = !result.IsDeactivated,
                PropertyDescription = result.LegalDescription ?? "",
                PropertyAccounts = result.PropertyAccounts.Select(x => x.Id.ToString()).ToList(),
                PropertyType = new KeyAndDescriptionReactModel(PropertyAccountType.GetFor(result.PropertyType.SelectedValue?.Key ?? "").OrDefault()),
                SitusAddress = _mediator.Send(new ConvertToReactUsAddressModel.Request(result.SitusAddress)).Result
            };
            return model;
        }
        
        protected override BankruptcyTractReactModel Handle(Request request)
        {
            return Convert(request.BankruptcyTract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyTractReactModel>
        {
            public BankruptcyTract BankruptcyTract { get; }

            public Request(BankruptcyTract bankruptcyTract)
            {
                BankruptcyTract = bankruptcyTract;
            }
        }
    }
}