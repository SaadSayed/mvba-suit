using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

using Party = SuitSystem.Core.Domain.Party;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class UpdateSuitCoPlaintiffAngular : RequestHandler<UpdateSuitCoPlaintiffAngular.Request, AngularResponseModel<SuitCoPlaintiffModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateSuitCoPlaintiffAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<SuitCoPlaintiffModel> Update(Party party, IHavePopulateSuitCoPlaintiffFields request)
        {
            var populateAlert = _mediator.Send(new PopulateSuitCaseCoPlaintiff.Request(request, party)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<SuitCoPlaintiffModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(party);
            var alert = notification.ToAlert("Co-Plaintiff was successfully updated.");
            var model = _mediator.Send(new ConvertToSuitCaseCoPlaintiffModel.Request(party)).Result;
            return new AngularResponseModel<SuitCoPlaintiffModel>(model, alert);
        }

        protected override AngularResponseModel<SuitCoPlaintiffModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<SuitCoPlaintiffModel>(null, alert);
            }

            var party = _mediator.GetParty(request.Id); // checked
            if (party.PartyType != SuitCaseEntityType.CoPlaintiff)
            {
                return new AngularResponseModel<SuitCoPlaintiffModel>
                {
                    Alert = Alert.Failure("Party " + request.Id + " is not a " + SuitCaseEntityType.CoPlaintiff.Description)
                };
            }
            return Update(party, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<SuitCoPlaintiffModel>>, IHavePopulateSuitCoPlaintiffFields
        {
            [TsNotNull, NotNull, ValidationType(typeof(Party))]
            public string Id { get; set; } = "";
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithId CoPlaintiff { get; set; } = new DropDownListRequestModelHavingSelectedValueWithId();
        }
    }
}