using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using Hold = SuitSystem.Core.Domain.Hold;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToPropertyAccountHoldModel : RequestHandler<ConvertToPropertyAccountHoldModel.Request, PropertyAccountHoldModel>
    {
        private readonly Dictionary<string, Hold> _holds;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToPropertyAccountHoldModel(
            IMediator mediator)
        {
            _mediator = mediator;
            _holds = mediator.GetUserSelectableHoldsInDisplayOrder().ToDictionary(x => x.Key, x => x);
        }

        private PropertyAccountHoldModel Convert(PropertyAccountHold propertyAccountHold)
        {
            var model = new PropertyAccountHoldModel();
            {
                var user = _mediator.Send(new TryGetUserByLoginNameResolveAlias.Request(propertyAccountHold.AlteringUser)).Result;
                if (!(user is null))
                {
                    model.CreatedBy = _mediator.Send(new ConvertToUserAngularModel.Request(user, false)).Result;
                }
            }
            model.HoldKey = propertyAccountHold.HoldKey;
            model.HoldName = _holds[propertyAccountHold.HoldKey].Name;
            model.HoldDate = propertyAccountHold.Date;
            return model;
        }

        protected override PropertyAccountHoldModel Handle(Request request)
        {
            return Convert(request.PropertyAccountHold);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<PropertyAccountHoldModel>
        {
            public Request([NotNull] PropertyAccountHold propertyAccountHold)
            {
                PropertyAccountHold = propertyAccountHold;
            }

            [NotNull]
            public PropertyAccountHold PropertyAccountHold { get; }
        }
    }
}