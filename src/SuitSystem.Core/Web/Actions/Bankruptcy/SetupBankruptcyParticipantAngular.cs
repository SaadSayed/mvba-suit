using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class SetupBankruptcyParticipantAngular : RequestHandler<SetupBankruptcyParticipantAngular.Request, BankruptcyParticipantAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupBankruptcyParticipantAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyParticipantAngularModel New(BankruptcyCase bankruptcyCase, string participantType)
        {

            var participantModel = _mediator.Send(new ConvertToBankruptcyParticipantAngularModel.Request(bankruptcyCase, participantType)).Result;
            return participantModel;
        }

        protected override BankruptcyParticipantAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new BankruptcyParticipantAngularModel
                {
                    Alert = alert
                };
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.CaseId); // checked
            return New(bankruptcyCase, request.ParticipantType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyParticipantAngularModel>
        {
            public Request(string caseId, string participantType)
            {
                CaseId = caseId;
                ParticipantType = participantType;
            }
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string CaseId { get; }
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyParticipantType))]
            public string ParticipantType { get; }
        }
    }
}