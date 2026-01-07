using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using Hold = SuitSystem.Core.Domain.Hold;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToPropertyAccountHoldListModel : RequestHandler<ConvertToPropertyAccountHoldListModel.Request, PropertyAccountHoldListModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToPropertyAccountHoldListModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private PropertyAccountHoldListModel Convert(IEnumerable<PropertyAccountHold> items)
        {
            if (items is null)
            {
                return new PropertyAccountHoldListModel();
            }

            var propertyAccountHolds = items
                .OrderByDescending(x => x.Date)
                .Select(x => _mediator.Send(new ConvertToPropertyAccountHoldModel.Request(x)).Result)
                .ToList();

            var allHoldsOrderedByPriority = _mediator.GetUserSelectableHoldsInDisplayOrder()
                .Select(GetPropertyAccountHoldModel)
                .ToList();

            var holdTypes = propertyAccountHolds.Select(x => x.HoldKey);
            var model = new PropertyAccountHoldListModel
            {
                AssignedHolds = propertyAccountHolds,
                UnAssignedHolds = allHoldsOrderedByPriority.Where(x => !holdTypes.Contains(x.HoldKey)).ToList(),
                Names = propertyAccountHolds.Any() ? string.Join(", ", propertyAccountHolds.Where(x => x.HoldDate.HasValue).OrderBy(x => x.Priority).Select(x => x.HoldName).ToArray()) : ""
            };
            return model;
        }

        private static PropertyAccountHoldModel GetPropertyAccountHoldModel(Hold x)
        {
            return new PropertyAccountHoldModel
            {
                Id = x.Id,
                HoldKey = x.Key,
                HoldName = x.Name,
                Priority = x.Priority
            };
        }

        protected override PropertyAccountHoldListModel Handle(Request request)
        {
            return Convert(request.Items);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<PropertyAccountHoldListModel>
        {
            public Request([CanBeNull] IEnumerable<PropertyAccountHold> items)
            {
                Items = items;
            }

            [CanBeNull]
            public IEnumerable<PropertyAccountHold> Items { get; }
        }
    }
}