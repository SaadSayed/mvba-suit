using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class ReactivateTractPropertyAccountAngular : RequestHandler<ReactivateTractPropertyAccountAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ReactivateTractPropertyAccountAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Reactivate(TractPropertyAccount tractPropertyAccount)
        {
            var numberActivePropertyAccountsThatHaveThisEnterpriseId = tractPropertyAccount.Tract.Case.ActiveTracts
                .SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x))
                .Count(x => x.EnterprisePropertyAccountId == tractPropertyAccount.EnterprisePropertyAccountId);

            if (numberActivePropertyAccountsThatHaveThisEnterpriseId > 0)
            {
                return Alert.Failure("Cannot Reactivate because the suit already has a Property Account with this Dataload Account Id.");
            }

            var alert = Reactivate2(tractPropertyAccount);
            if (alert.IsSuccess())
            {
                var parties = _mediator.Send(new ConvertToPartiesAction.Request(tractPropertyAccount)).Result;
                foreach (var party in parties)
                {
                    tractPropertyAccount.Tract.Case.Parties.Add(party);
                }

                var coPlaintiffs = tractPropertyAccount.Tract.TractCoPlaintiffs.Select(x => x.CommonCoPlaintiff).Distinct().ToList();
                foreach (var coPlaintiff in coPlaintiffs)
                {
                    if (tractPropertyAccount.Tract.Case.Parties.Where(x => x.PartyType == SuitCaseEntityType.CoPlaintiff).Any(x => x.CoPlaintiff == coPlaintiff))
                    {
                        continue;
                    }

                    var model = new CreateSuitCoPlaintiffAngular.Request
                    {
                        CoPlaintiff = new DropDownListRequestModelHavingSelectedValueWithId
                        {
                            SelectedValue = new SelectedValueWithId { Id = coPlaintiff.Id }
                        },
                    };

                    var party = new Party();

                    var populateAlert = _mediator.Send(new PopulateSuitCaseCoPlaintiff.Request(model, party)).Result;
                    if (!populateAlert.IsSuccess())
                    {
                        return populateAlert;
                    }

                    party.Case = tractPropertyAccount.Tract.Case;

                    tractPropertyAccount.Tract.Case.Parties.Add(party);
                }

                _mediator.SaveToSqlServer(tractPropertyAccount.Tract.Case);
            }

            return alert.BuildAlert<TractPropertyAccount>(Operation.Reactivate);
        }

        private Alert Reactivate2(TractPropertyAccount tractPropertyAccount)
        {
            if (!tractPropertyAccount.Inactive)
            {
                return Alert.Failure("Tract Property Account has already been reactivated");
            }

            var user = _mediator.CurrentUser();
            // ReSharper disable once ConditionIsAlwaysTrueOrFalse
            if (user is null)
                // ReSharper disable HeuristicUnreachableCode
            {
                return Alert.Failure("User is not a valid user in " + Core.Constants.SystemName);
            }
            // ReSharper restore HeuristicUnreachableCode

            tractPropertyAccount.Inactive = false;
            return _mediator.SaveToSqlServer(tractPropertyAccount);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var tractPropertyAccount = _mediator.GetTractPropertyAccount(request.Id); // checked

            return Reactivate(tractPropertyAccount);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(TractPropertyAccount))]
            public string Id { get; set; } = "";
        }
    }
}