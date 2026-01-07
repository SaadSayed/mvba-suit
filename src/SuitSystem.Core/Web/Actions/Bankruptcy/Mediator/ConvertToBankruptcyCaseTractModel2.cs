using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToBankruptcyCaseTractModel2 : RequestHandler<ConvertToBankruptcyCaseTractModel2.Request, BankruptcyCaseTractModel2>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToBankruptcyCaseTractModel2(
            IValidationService validationService,
            IMediator mediator)
        {
            _validationService = validationService;
            _mediator = mediator;
        }

        private BankruptcyCaseTractModel2 Convert(BankruptcyCase @case, User user)
        {
            var model = GetTractModel(@case);

            var enterprisePropertyAccounts = _mediator.Send(new GetDistinctBatchPropertyAccountsNotAlreadyInCase.Request(user, @case)).Result.ToList();
            var jurisdictionCache = _mediator.GetJurisdictionCache();
            model.BatchJurisdiction = new DropDownListModel
            {
                Values = enterprisePropertyAccounts.Select(x => new KeyValue(x.EnterprisePropertyAccountId, $"{jurisdictionCache.Get(x.JurisdictionKey).ContractSortName} - {x.OwnerName} - {x.AccountNumber}")).ToList()
            };
            model.HasBatchJurisdictions = model.BatchJurisdiction.Values.Any();
            return model;
        }

        private BankruptcyCaseTractModel2 Convert(BankruptcyCase @case, User user, EnterprisePropertyAccount source)
        {
            var model = Convert(@case, user);
            model.EnterprisePropertyAccountId = source.EnterprisePropertyAccountId;
            model.AccountNumber = source.AccountNumber;
            model.LegalDescription = source.LegalDescription;
            model.AssessedName = source.OwnerName;
            model.BatchJurisdiction.SelectedValue = model.BatchJurisdiction.Values.FirstOrDefault(x => x.Key == source.EnterprisePropertyAccountId) ?? new KeyValue();
            var propertyType = PropertyAccountType.GetFor(source.PropertyType).OrDefault();
            model.PropertyType.SelectedValue = GetPropertyAccountTypesDropDownList.GetItem(propertyType);
            model.PropertyAccount = _mediator.Send(new ConvertToPropertyAccountAngularModel.Request(@case, source)).Result;
            model.SitusAddress = model.PropertyAccount.SitusAddress;

            return model;
        }

        private BankruptcyCaseTractModel2 Convert(BankruptcyTract source)
        {
            var @case = source.BankruptcyCase;
            var model = GetTractModel(@case);

            model.Id = source.Id;
            model.IsDeactivated = source.HasBeenDismissed;
            model.TractNumber = source.Inactive ? 0 : source.DisplayOrderNumber;
            model.DisplayOrderNumber = source.DisplayOrderNumber;
            model.AccountNumber = source.AccountNumber;
            model.LegalDescription = source.LegalDescription;
            model.AssessedName = source.AssessedName;
            if (!(source.AccountType is null))
            {
                model.PropertyType.SelectedValue = GetPropertyAccountTypesDropDownList.GetItem(source.AccountType);
            }

            model.SitusAddress = _mediator.Send(new ConvertToAngularUsAddressModel.Request(source.SitusAddress)).Result;

            var activeTracts = @case.BankruptcyTracts.ToArray();
            var previous = activeTracts.Previous(source, source);
            var next = activeTracts.Next(source, source);
            model.Previous = new PreviousNext(previous.Id, previous.AccountNumber, previous.DisplayOrderNumber < source.DisplayOrderNumber);
            model.Next = new PreviousNext(next.Id, next.AccountNumber, next.DisplayOrderNumber > source.DisplayOrderNumber);

            model.BankruptcyClaims = source.BankruptcyPropertyAccounts.SelectMany(y => y.BankruptcyClaims)
                .Select(GetBankruptcyClaimModel2)
                .ToList();

            model.PropertyAccounts = GetPropertyAccounts(source.BankruptcyPropertyAccounts.Where(x => !x.Inactive));
            model.InactivePropertyAccounts = GetPropertyAccounts(source.BankruptcyPropertyAccounts.Where(x => x.Inactive));
            return model;
        }

        private static BankruptcyClaimModel2 GetBankruptcyClaimModel2(BankruptcyClaim x)
        {
            return new BankruptcyClaimModel2
            {
                BaseTax = x.BaseTax.FormatAsDollarValue(),
                TotalDue = x.TotalDue.FormatAsDollarValue(),
                YearsDue = x.YearsDue,
                EstimatedYears = x.EstimatedYears,
                Claimant = x.Claimant.Name,
                ClaimantId = x.Claimant.Id,
                ClaimId = x.Id,
                ClaimCreateDate = x.BankruptcyCaseEvent.CreateDate.DisplayAs_9_23_1976(),
                BankruptcyCaseEventDetails = $"{x.BankruptcyCaseEvent.Event.GetBankruptcyCaseEventDescription(x.BankruptcyCaseEvent)} for Account {x.BankruptcyPropertyAccount.AccountNumber}"
            };
        }

        private List<TractPropertyAccountListItemAngularModel> GetPropertyAccounts(IEnumerable<BankruptcyPropertyAccount> propertyAccounts)
        {
            return propertyAccounts
                .Select(x =>
                {
                    _mediator.Send(new UpdateBankruptcyTaxRecordCurrentTotalDues.Request(x)).Wait();
                    var propertyAccountModel = new TractPropertyAccountListItemAngularModel
                    {
                        Id = x.Id,
                        AccountNumber = x.AccountNumber,
                        GeoNumber = x.GeoNumber,
                        JurisdictionName = x.Jurisdiction.ContractSortName,
                        TotalTax = x.BankruptcyTaxRecords.Sum(y => y.CurrentTotalDue).FormatAsDollarValue(),
                        EnterprisePropertyAccountId = x.EnterprisePropertyAccountId
                    };
                    return propertyAccountModel;
                })
                .ToList();
        }

        private BankruptcyCaseTractModel2 GetTractModel(BankruptcyCase @case)
        {
            var model = new BankruptcyCaseTractModel2
            {
                PropertyType = _mediator.Send(new GetPropertyAccountTypesDropDownList.Request()).Result,
                CaseId = @case.Id,
                CaseDetails = @case.GetCaseDetails(),
                SitusAddress = _mediator.Send(new ConvertToAngularUsAddressModel.Request(new Address { State = State.Texas })).Result
            };
            var validations = _validationService.For<BankruptcyTract, BankruptcyCaseTractModel2>().GetValidations(model);
            model.Validation = new ValidationModel(validations);
            return model;
        }

        protected override BankruptcyCaseTractModel2 Handle(Request request)
        {
            if (!(request.BankruptcyCase is null) && !(request.User is null))
            {
                if (!(request.EnterprisePropertyAccount is null))
                {
                    return Convert(request.BankruptcyCase, request.User, request.EnterprisePropertyAccount);
                }

                return Convert(request.BankruptcyCase, request.User);
            }

            return Convert(request.BankruptcyTract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyCaseTractModel2>
        {
            public Request(BankruptcyCase bankruptcyCase, User user, EnterprisePropertyAccount enterprisePropertyAccount = null)
            {
                BankruptcyCase = bankruptcyCase;
                User = user;
                EnterprisePropertyAccount = enterprisePropertyAccount;
            }

            public Request(BankruptcyTract bankruptcyTract)
            {
                BankruptcyTract = bankruptcyTract;
            }

            public BankruptcyTract BankruptcyTract { get; }
            public BankruptcyCase BankruptcyCase { get; }
            public User User { get; }
            public EnterprisePropertyAccount EnterprisePropertyAccount { get; }
        }
    }
}