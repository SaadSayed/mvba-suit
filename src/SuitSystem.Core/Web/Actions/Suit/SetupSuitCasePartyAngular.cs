using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class SetupSuitCasePartyAngular : RequestHandler<SetupSuitCasePartyAngular.Request, SuitCasePartyModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupSuitCasePartyAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SuitCasePartyModel NewParty(Case @case, SuitCaseEntityType partyType)
        {
            var model = _mediator.Send(new ConvertToPartyModel.Request(@case, partyType)).Result;
            if (@case.ArePlaintiffsLocked)
            {
                // put up a warning that a change in plaintiffs will require an amended petition
                model.Alert = Alert.Success($"Adding a new {partyType.Description} may require that the Petition be amended");
            }

            return model;
        }

        protected override SuitCasePartyModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SuitCasePartyModel
                {
                    Alert = alert
                };
            }

            var @case = _mediator.GetSuitCase(request.CaseIdOrKey); // checked

            return NewParty(@case, request.PartyType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitCasePartyModel>
        {
            public Request(string caseIdOrKey, SuitCaseEntityType partyType)
            {
                CaseIdOrKey = caseIdOrKey;
                PartyType = partyType;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Case), FieldValidationType.DomainTypeIdOrKey)]
            public string CaseIdOrKey { get; }
            [TsNotNull, NotNull]
            public SuitCaseEntityType PartyType { get; }
        }
    }
}