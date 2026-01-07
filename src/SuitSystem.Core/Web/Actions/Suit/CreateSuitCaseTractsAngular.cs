using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class CreateSuitCaseTractsAngular : RequestHandler<CreateSuitCaseTractsAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateSuitCaseTractsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Create(Case @case, IList<string> requestEnterprisePropertyAccountIds)
        {
            var enterprisePropertyAccounts = requestEnterprisePropertyAccountIds
                .Select(x => _mediator.TryGetEnterprisePropertyAccount(x))
                .Where(x => null != x)
                .ToList();
            var tracts = _mediator.Send(new ConvertToSuitCaseTractList.Request(enterprisePropertyAccounts)).Result;

            foreach (var tract in tracts)
            {
                var accountNumberJurisdictionLookup = @case
                    .Tracts.SelectMany(x => TractPropertyAccountFilter.All.GetFrom(x))
                    .Select(x => x.AccountNumber + "|" + x.Jurisdiction.Id)
                    .ToHashSet();
                var duplicates = TractPropertyAccountFilter.All.GetFrom(tract)
                    .Where(x => accountNumberJurisdictionLookup.Contains(x.AccountNumber + "|" + x.Jurisdiction.Id))
                    .ToList();
                if (duplicates.Any())
                {
                    return Alert.Failure("Cannot add duplicate Property Accounts to the same case (" + duplicates.Select(x => x.AccountNumber).Join(", ") + ").");
                }
            }

            var saveNotification = new Notification();
            var newPlaintiffCount = 0;
            foreach (var tract in tracts)
            {
                @case.Tracts.Add(tract);
                foreach (var defendant in @case.ActiveDefendants)
                {
                    defendant.LinkTract(tract);
                }

                var saveAlert = _mediator.SaveToSqlServer(tract);
                foreach (var defendant in @case.ActiveDefendants)
                {
                    _mediator.SaveToSqlServer(defendant);
                }

                if (saveAlert.IsSuccess())
                {
                    newPlaintiffCount += _mediator.Send(new AddTractParties.Request(tract, tract.Case, tract.Case.Parties.ToArray())).Result;
                    _mediator.Send(new GenerateTractAddedLastAction.Request(tract)).Wait();
                }

                saveNotification.Add(saveAlert.ToNotification());
            }

            var alert = saveNotification.IsValid
                ? Alert.Success(tracts.Count == 1 ? "Tract was successfully saved." : "Tracts were successfully saved.")
                : saveNotification.BuildAlert<Tract>(Operation.Save);
            return newPlaintiffCount > 0 ? new PlaintiffsAddedToLockedCaseWarningAlert(alert, newPlaintiffCount) : alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var @case = _mediator.GetSuitCase(request.CaseId); // checked

            return Create(@case, request.EnterprisePropertyAccountIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Case), FieldValidationType.DomainTypeIdOrKey)]
            public string CaseId { get; set; } = "";
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(FieldValidationType.EnterprisePropertyAccount), ValidationFieldLabel("Enterprise Property Account")]
            public IList<string> EnterprisePropertyAccountIds { get; set; } = new List<string>();
        }
    }
}