using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class DeleteSelectedBankruptcyCustomParticipantsReact : RequestHandler<DeleteSelectedBankruptcyCustomParticipantsReact.Request, Alert>
    {
        private readonly IMediator _mediator;


        [System.Diagnostics.DebuggerStepThrough]
        public DeleteSelectedBankruptcyCustomParticipantsReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Delete(IList<string> participantIds)
        {
            foreach (var id in participantIds)
            {
                var alert = _mediator.Send(new DeleteBankruptcyCustomParticipantByIdReact.Request(id)).Result;
                if (!alert.IsSuccess())
                {
                    return alert;
                }
            }

            return Alert.Empty().BuildAlert<Participant>(Operation.Delete);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            return Delete(request.CustomParticipantIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Participant))]
            public IList<string> CustomParticipantIds { get; } = new List<string>();
        }
    }
}