using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class ConvertUncertainAttorneyToParticipantReact : RequestHandler<ConvertUncertainAttorneyToParticipantReact.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertUncertainAttorneyToParticipantReact(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Convert(BankruptcyAttorney bankruptcyAttorney)
        {
            var @case = bankruptcyAttorney.BankruptcyCase;
            var participant = bankruptcyAttorney.MapTo<Participant>(x => x.Id);
            participant.ParticipantType = BankruptcyParticipantType.Custom; // why?
            participant.CustomParticipantType = bankruptcyAttorney.Name; // why?

            @case.Participants.Add(participant);
            _mediator.SaveToSqlServer(participant);

            var result = _saveService.Delete<BankruptcyAttorney>(bankruptcyAttorney.Id);
            @case.Attorneys.Remove(bankruptcyAttorney);
            foreach (var p in @case.Participants)
            {
                p.Attorneys.Remove(bankruptcyAttorney);
                _mediator.SaveToSqlServer(p);
            }

            if (result.IsSuccess())
            {
                _mediator.SaveToSqlServer(@case);
            }
            return !result.IsSuccess()
                ? Alert.Failure("Attorney was added as a Participant but could not be removed as an Attorney automatically.")
                : Alert.Success("Attorney was converted to a Participant. Please check the participant type.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var bankruptcyAttorney = _mediator.GetBankruptcyAttorney(request.BankruptcyAttorneyId); // checked

            return Convert(bankruptcyAttorney);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<Alert>
        {
            public Request(string bankruptcyAttorneyId)
            {
                BankruptcyAttorneyId = bankruptcyAttorneyId;
            }
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyAttorney))]
            public string BankruptcyAttorneyId { get; }
        }
    }
}