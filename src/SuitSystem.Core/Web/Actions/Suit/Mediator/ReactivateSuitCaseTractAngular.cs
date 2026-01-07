using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Mediator;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class ReactivateSuitCaseTractAngular : RequestHandler<ReactivateSuitCaseTractAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ReactivateSuitCaseTractAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Reactivate(Tract tract)
        {
            var activeCasePropertyAccountEnterpriseIdLookup = tract.Case.ActiveTracts
                .SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x))
                .Where(x => !(x.EnterprisePropertyAccountId is null))
                .Select(x => x.EnterprisePropertyAccountId)
                .ToHashSet();

            if (TractPropertyAccountFilter.Active.GetFrom(tract).Select(x => x.EnterprisePropertyAccountId).Any(activeCasePropertyAccountEnterpriseIdLookup.Contains))
            {
                return Alert.Failure("Cannot Reactivate because the suit already has a Property Account with a Dataload Account Id from this Tract.");
            }

            var notification = Reactivate2(tract);
            if (notification.IsValid)
            {
                var parties = _mediator.Send(new ConvertToPartiesAction.Request(tract)).Result;
                foreach (var party in parties)
                {
                    tract.Case.Parties.Add(party);
                }

                var coPlaintiffs = tract.TractCoPlaintiffs.Select(x => x.CommonCoPlaintiff).Distinct().ToList();
                foreach (var coPlaintiff in coPlaintiffs)
                {
                    if (tract.Case.Parties.Where(x => x.PartyType == SuitCaseEntityType.CoPlaintiff).Any(x => x.CoPlaintiff == coPlaintiff))
                    {
                        continue;
                    }

                    var partyModel = new CreateSuitCoPlaintiffAngular.Request
                    {
                        CoPlaintiff = new DropDownListRequestModelHavingSelectedValueWithId
                        {
                            SelectedValue = new SelectedValueWithId { Id = coPlaintiff.Id }
                        }
                    };
                    var party = new Party
                    {
                        Case = tract.Case
                    };

                    _mediator.Send(new PopulateSuitCaseCoPlaintiff.Request(partyModel, party)).Wait();
                    tract.Case.Parties.Add(party);
                }

                _mediator.SaveToSqlServer(tract.Case);
            }

            return notification.BuildAlert<Tract>(Operation.Reactivate);
        }

        private Notification Reactivate2(Tract tract)
        {
            if (!tract.Inactive)
            {
                return Notification.ErrorFor("Tract has already been reactivated");
            }

            var user = _mediator.CurrentUser();
            // ReSharper disable once ConditionIsAlwaysTrueOrFalse
            if (user is null)
                // ReSharper disable HeuristicUnreachableCode
            {
                return Notification.ErrorFor("User is not a valid user in " + Core.Constants.SystemName);
            }
            // ReSharper restore HeuristicUnreachableCode

            tract.Inactive = false;

            var currentDate = _mediator.CurrentDateTime();
            var @case = tract.Case;
            var caseEvent = new CaseEvent
            {
                CreateDate = currentDate,
                EventDate = currentDate,
                CreatedBy = user,
                Event = SuitCaseEventType.TractReactivatedInCase,
                LastActionMessage = $"Tract {tract.AccountNumber} reactivated in Case {@case.GetCaseNumber()} (Suit Filed on {@case.FileDate.DisplayAs_9_23_1976()})",
                Document = DocumentType.None,
                Details = tract.AccountNumber,
                ReferenceId = tract.Id,
                Case = @case
            };

            _mediator.Send(new AddEventToCaseHistory.Request(@case, caseEvent)).Wait();

            var tractsForCase = tract.Case.Tracts.ToList();
            tractsForCase.NormalizeDisplayOrderNumbers();

            return _mediator.SaveToSqlServer(tract).ToNotification();
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var tract = _mediator.GetTract(request.Id); // checked

            return Reactivate(tract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Tract))]
            public string Id { get; set; } = "";
        }
    }
}