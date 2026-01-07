using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class AddNonMvbaClientTaxesToTractAngular : RequestHandler<AddNonMvbaClientTaxesToTractAngular.Request, NonMvbaClientTractAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public AddNonMvbaClientTaxesToTractAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private NonMvbaClientTractAngularModel Add(Tract tract, Party party, Request request)
        {
            var nonMvbaClientTract = new NonMvbaClientTract
            {
                Party = party,
                Tract = tract,
                TaxYear = request.AddNoTaxesDue || request.AddAmountNotProvided ? null : request.AddTaxYears,
                TotalDue = request.AddAmountNotProvided ? null : request.AddTotalDue.TryGetDecimal(),
                AmountNotProvided = request.AddAmountNotProvided,
                NoTaxesDue = request.AddNoTaxesDue
            };
            tract.NonMvbaClients.Add(nonMvbaClientTract);
            var notification = _mediator.SaveToSqlServer(nonMvbaClientTract);
            var nonMvbaClient = _mediator.Send(new ConvertToNonMvbaClientTractModel2.Request(tract)).Result;
            nonMvbaClient.Alert = notification.ToAlert("Intervenor taxes successfully saved.");
            return nonMvbaClient;
        }

        protected override NonMvbaClientTractAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new NonMvbaClientTractAngularModel
                {
                    Alert = alert
                };
            }

            var tract = _mediator.GetTract(request.TractId); // checked
            // ReSharper disable once PossibleNullReferenceException
            var party = _mediator.GetParty(request.AddParty.SelectedValue.Id); // checked

            return Add(tract, party, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<NonMvbaClientTractAngularModel>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Party))]
            public DropDownListRequestModelHavingSelectedValueWithId AddParty { get; set; } = new DropDownListRequestModelHavingSelectedValueWithId();
            [TsNull, CanBeNull]
            public string AddTaxYears { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.NonNegativeDollarAmount)]
            public string AddTotalDue { get; set; }
            public bool AddAmountNotProvided { get; set; }
            public bool AddNoTaxesDue { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(Tract))]
            public string TractId { get; set; } = "";
        }
    }
}