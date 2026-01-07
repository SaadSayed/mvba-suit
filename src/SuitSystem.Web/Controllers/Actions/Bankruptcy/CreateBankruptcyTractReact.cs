using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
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
    public sealed class CreateBankruptcyTractReact : RequestHandler<CreateBankruptcyTractReact.Request, ReactResponseModel<BankruptcyTractReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateBankruptcyTractReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyTractReactModel> Create(BankruptcyCase bankruptcyCase, IHaveCreateBankruptcyTractFieldsReact request)
        {
            BankruptcyTract bankruptcyTract = null;

            var accountNumberJurisdictionLookup = bankruptcyCase.BankruptcyTracts
                .SelectMany(x => x.BankruptcyPropertyAccounts)
                .Select(x => x.EnterprisePropertyAccountId)
                .ToHashSet();

            EnterprisePropertyAccount enterprisePropertyAccount = null;
            if (!string.IsNullOrEmpty(request.EnterprisePropertyAccountId))
            {
                enterprisePropertyAccount = _mediator.TryGetEnterprisePropertyAccount(request.EnterprisePropertyAccountId);

                if (!(enterprisePropertyAccount is null))
                {
                    var bankruptcyPropertyAccounts = bankruptcyCase.BankruptcyTracts
                        .SelectMany(x => x.BankruptcyPropertyAccounts)
                        .ToList();

                    var accountsWithSameAccountNumber = bankruptcyPropertyAccounts
                        .Where(x => x.AccountNumber.Trim() == enterprisePropertyAccount.AccountNumber.Trim())
                        .ToList();

                    if (accountsWithSameAccountNumber.Count > 0)
                    {
                        var tractList = accountsWithSameAccountNumber.Select(x => x.BankruptcyTract.AccountNumber).Distinct().ToList();
                        var tractInfo = tractList.CombineAsEnglishSentence();
                        var sOrEmpty = tractList.Count > 1 ? "s" : "";
                        return new ReactResponseModel<BankruptcyTractReactModel>
                        {
                            Alert = Alert.Failure($"Cannot create a Tract with Account Number {enterprisePropertyAccount.AccountNumber} as that Account Number already exists in Tract{sOrEmpty} {tractInfo}.")
                        };
                    }
                }

                bankruptcyTract = _mediator.Send(new ConvertToBankruptcyCaseTract.Request(enterprisePropertyAccount ?? new EnterprisePropertyAccount())).Result;
            }

            if (bankruptcyTract is null)
            {
                bankruptcyTract = new BankruptcyTract();
            }

            var populateAlert = _mediator.Send(new PopulateBankruptcyCaseTract.Request(request, bankruptcyTract)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<BankruptcyTractReactModel>(null, populateAlert);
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
                return new ReactResponseModel<BankruptcyTractReactModel>
                {
                    Alert = alert
                };
            }

            var model = _mediator.Send(new ConvertToBankruptcyTractReactModel.Request(bankruptcyTract)).Result;
            return new ReactResponseModel<BankruptcyTractReactModel>(model, alert);
        }

        protected override ReactResponseModel<BankruptcyTractReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<BankruptcyTractReactModel>
                {
                    Alert = alert
                };
            }

            var bankruptcyCase = _mediator.GetBankruptcyCase(request.BankruptcyCaseId); // checked

            return Create(bankruptcyCase, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyTractReactModel>>, IHaveCreateBankruptcyTractFieldsReact
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string BankruptcyCaseId { get; set; } = "";
            [TsNotNull]
            public string AccountNumber { get; set; } = "";
            [TsNotNull]
            public string PropertyTypeKey { get; set; } = "";
            [TsNull]
            public string AssessedName { get; set; }
            [TsNull]
            public string PropertyDescription { get; set; }
            [TsNull]
            public RequestUsAddressModel SitusAddress { get; set; }
            [TsNull]
            public string EnterprisePropertyAccountId { get; set; }
        }
    }
}