using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class CreateBankruptcyTractsAngular : RequestHandler<CreateBankruptcyTractsAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateBankruptcyTractsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Create(BankruptcyCase bankruptcyCase, IList<EnterprisePropertyAccount> enterprisePropertyAccounts)
        {
            var bankruptcyTracts = _mediator.Send(new ConvertToBankruptcyCaseTractList.Request(enterprisePropertyAccounts)).Result;

            foreach (var tract in bankruptcyTracts)
            {
                var accountNumberJurisdictionLookup = bankruptcyCase
                    .BankruptcyTracts.SelectMany(x => x.BankruptcyPropertyAccounts.Where(y => !y.Inactive))
                    .Select(x => x.AccountNumber + "|" + x.Jurisdiction.Id)
                    .ToHashSet();
                var duplicates = tract.BankruptcyPropertyAccounts.Where(y => !y.Inactive)
                    .Where(x => accountNumberJurisdictionLookup.Contains(x.AccountNumber + "|" + x.Jurisdiction.Id))
                    .ToList();
                if (duplicates.Any())
                {
                    return Alert.Failure("Cannot add duplicate Property Accounts to the same case (" + duplicates.Select(x => x.AccountNumber).Join(", ") + ").");
                }
            }

            var saveNotification = new Notification();
            foreach (var tract in bankruptcyTracts)
            {
                bankruptcyCase.BankruptcyTracts.Add(tract);
                var alert = _mediator.SaveToSqlServer(tract);

                if (alert.IsSuccess())
                {
                    _mediator.Send(new GenerateBankruptcyAddedLastAction.Request(tract)).Wait();
                }

                saveNotification.Add(alert.ToNotification());
            }

            return saveNotification.IsValid
                ? Alert.Success(bankruptcyTracts.Count == 1 ? "Bankruptcy Tract was successfully saved." : "Bankruptcy Tracts were successfully saved.")
                : saveNotification.BuildAlert<BankruptcyTract>(Operation.Save);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var bankruptcyCase = _mediator.GetBankruptcyCase(request.CaseId); // checked
            var enterprisePropertyAccounts = request.EnterprisePropertyAccountIds
                .Select(x => _mediator.TryGetEnterprisePropertyAccount(x))
                .Where(x => null != x)
                .ToList();

            if (!enterprisePropertyAccounts.Any())
            {
                return Alert.Failure("Select at least one property account.");
            }
            return Create(bankruptcyCase, enterprisePropertyAccounts);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string CaseId { get; set; } = "";
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> EnterprisePropertyAccountIds { get; set; } = new List<string>();
        }
    }
}