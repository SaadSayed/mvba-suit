using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Web.Controllers.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class CreateBankruptcyTractAngular : RequestHandler<CreateBankruptcyTractAngular.Request, AngularResponseModel<BankruptcyTractAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateBankruptcyTractAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<BankruptcyTractAngularModel> Create(BankruptcyCase bankruptcyCase, Request request)
        {
            BankruptcyTract bankruptcyTract = null;

            var accountNumberJurisdictionLookup = bankruptcyCase.BankruptcyTracts.SelectMany(x => x.BankruptcyPropertyAccounts)
                .Select(x => x.EnterprisePropertyAccountId)
                .ToHashSet();

            EnterprisePropertyAccount enterprisePropertyAccount = null;
            if (!string.IsNullOrEmpty(request.EnterprisePropertyAccountId))
            {
                enterprisePropertyAccount = _mediator.TryGetEnterprisePropertyAccount(request.EnterprisePropertyAccountId);
                bankruptcyTract = _mediator.Send(new ConvertToBankruptcyCaseTract.Request(enterprisePropertyAccount ?? new EnterprisePropertyAccount())).Result;
            }

            if (bankruptcyTract is null)
            {
                bankruptcyTract = new BankruptcyTract();
            }

            var situsAddressModel = request.SitusAddress is null
                ? null
                : new RequestUsAddressModel
                {
                    CareOf = request.SitusAddress.CareOf,
                    Street = request.SitusAddress.Street,
                    City = request.SitusAddress.City,
                    StateKey = request.SitusAddress.State?.SelectedValue?.Key,
                    ZipCode = request.SitusAddress.ZipCode,
                    ZipPlus = request.SitusAddress.ZipPlus
                };
            var populateAlert = _mediator.Send(new PopulateBankruptcyCaseTract.Request(new CreateBankruptcyTractReact.Request
            {
                AccountNumber = request.AccountNumber,
                AssessedName = request.AssessedName,
                BankruptcyCaseId = request.CaseId,
                EnterprisePropertyAccountId = request.EnterprisePropertyAccountId,
                PropertyDescription = request.LegalDescription,
                PropertyTypeKey = request.PropertyType?.SelectedValue?.Key ?? PropertyAccountType.GetDefault().Key,
                SitusAddress = situsAddressModel
            }, bankruptcyTract)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<BankruptcyTractAngularModel>(null, populateAlert);
            }

            bankruptcyTract.BankruptcyCase = bankruptcyCase;
            bankruptcyTract.BankruptcyCase.BankruptcyTracts.Add(bankruptcyTract);

            Alert alert;
            var duplicates = bankruptcyTract.BankruptcyPropertyAccounts
                .Where(x => accountNumberJurisdictionLookup.Contains(x.EnterprisePropertyAccountId))
                .ToList();
            if (duplicates.Any())
            {
                alert = Alert.Failure("Cannot add duplicate Property Accounts to the same case (" + duplicates.Select(x => x.AccountNumber).Join(", ") + ").");
            }
            else
            {
                bankruptcyCase.BankruptcyTracts.Add(bankruptcyTract);
                alert = _mediator.SaveToSqlServer(bankruptcyTract);
                if (alert.IsSuccess())
                {
                    if (!(enterprisePropertyAccount is null))
                    {
                        _mediator.Send(new LinkAccountToBankruptcy.Request(bankruptcyCase, enterprisePropertyAccount)).Wait();
                    }
                }
            }

            alert = alert.BuildAlert<BankruptcyTract>(Operation.Save);
            if (!alert.IsSuccess())
            {
                return new AngularResponseModel<BankruptcyTractAngularModel>
                {
                    Alert = alert
                };
            }

            var model = _mediator.Send(new ConvertToBankruptcyCaseTractAngularModel.Request(bankruptcyTract)).Result;
            return new AngularResponseModel<BankruptcyTractAngularModel>(model, alert);
        }

        protected override AngularResponseModel<BankruptcyTractAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<BankruptcyTractAngularModel>
                {
                    Alert = alert
                };
            }

            var bankruptcyCase = _mediator.GetBankruptcyCase(request.CaseId); // checked

            return Create(bankruptcyCase, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<BankruptcyTractAngularModel>>, IHaveCreateBankruptcyTractFieldsAngular
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string CaseId { get; set; } = "";
            [TsNotNull]
            public string AccountNumber { get; set; } = "";
            [TsNull]
            public string AssessedName { get; set; }
            [TsNull]
            public string LegalDescription { get; set; }
            [TsNull]
            public AddressRequestModel SitusAddress { get; set; }
            public int DisplayOrderNumber { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey PropertyType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public string EnterprisePropertyAccountId { get; set; }
        }
    }
}