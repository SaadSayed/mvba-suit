using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class DeleteDefendantByIdAngular : RequestHandler<DeleteDefendantByIdAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteDefendantByIdAngular(
            IMediator mediator,
            ISaveService saveService,
            IRepository repository)
        {
            _mediator = mediator;
            _saveService = saveService;
            _repository = repository;
        }

        private Alert Delete(Defendant defendant)
        {
            if (defendant.Inactive && !_mediator.CurrentUserPermissions().IsAdmin)
            {
                return Alert.Failure("Cannot delete a defendant that has been dismissed.");
            }

            var @case = defendant.Case;
            var defendantEvents = @case.CaseHistory
                .Where(x => x.ReferenceId == defendant.Id && x.Event == SuitCaseEventType.DefendantComment)
                .ToList();
            foreach (var defendantEvent in defendantEvents)
            {
                @case.CaseHistory.Remove(defendantEvent);
            }

            defendant.UnlinkAllTracts();

            var notification = _saveService.Delete<Defendant>(defendant.Id);
            @case.Defendants.Remove(defendant);
            var orderNumbersBefore = @case.Defendants.Select(x => x.DisplayOrderNumber).ToList();
            @case.Defendants.NormalizeDisplayOrderNumbers();
            for (var index = 0; index < @case.Defendants.Count; index++)
            {
                var def = @case.Defendants[index];
                if (def.DisplayOrderNumber == orderNumbersBefore[index])
                {
                    continue;
                }

                _repository.SaveOrUpdate(def); // don't perform validation here otherwise errors for other defendants confuse the user
            }

            _mediator.SaveToSqlServer(@case);
            var alert = notification.BuildAlert<Defendant>(Operation.Delete);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var defendant = _mediator.GetDefendant(request.Id); // checked

            return Delete(defendant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Defendant))]
            public string Id { get; set; } = "";
        }
    }
}