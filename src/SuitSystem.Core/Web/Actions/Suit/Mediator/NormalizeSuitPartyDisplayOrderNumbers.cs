using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class NormalizeSuitPartyDisplayOrderNumbers : RequestHandler<NormalizeSuitPartyDisplayOrderNumbers.Request, Alert>
    {
        private readonly IDisplayOrderService _displayOrderService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public NormalizeSuitPartyDisplayOrderNumbers(
            IDisplayOrderService displayOrderService,
            IMediator mediator)
        {
            _displayOrderService = displayOrderService;
            _mediator = mediator;
        }

        private Alert NormalizeDefendantDisplayOrderNumbers(int id, IReadOnlyCollection<int> sortOrder, SuitCaseEntityType entityType)
        {
            var @case = _mediator.TryGetSuitCase(id);
            if (@case is null)
            {
                return Alert.GetIdInvalidForTypeAlert<Case>(id.ToString());
            }

            if (sortOrder.Any())
            {
                var parties = @case.Parties.Where(x => !x.Inactive).Where(x => x.PartyType == entityType).ToList();
                _displayOrderService.ReAssignDisplayOrder(sortOrder, parties);
            }

            var notification = _mediator.SaveToSqlServer(@case);
            return notification.ToAlert($"{entityType.Description}s were successfully ordered");
        }

        protected override Alert Handle(Request request)
        {
            return NormalizeDefendantDisplayOrderNumbers(request.Id, request.SortOrder, request.EntityType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(int id, IReadOnlyCollection<int> sortOrder, SuitCaseEntityType entityType)
            {
                Id = id;
                SortOrder = sortOrder;
                EntityType = entityType;
            }

            public int Id { get; }
            public IReadOnlyCollection<int> SortOrder { get; }
            public SuitCaseEntityType EntityType { get; }
        }
    }
}