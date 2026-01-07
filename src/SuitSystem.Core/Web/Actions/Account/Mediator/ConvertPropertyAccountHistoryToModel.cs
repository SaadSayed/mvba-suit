using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertPropertyAccountHistoryToModel : RequestHandler<ConvertPropertyAccountHistoryToModel.Request, PropertyAccountHistoryModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertPropertyAccountHistoryToModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private PropertyAccountHistoryModel Convert(PropertyAccountHistory propertyAccountHistory, UserCache userCache)
        {
            var model = propertyAccountHistory.MapTo<PropertyAccountHistoryModel>(x => x.Description);
            if (!(propertyAccountHistory.DeletingUser is null))
            {
                var user = userCache.TryGet(propertyAccountHistory.DeletingUser);
                if (!(user is null))
                {
                    model.DeletedBy = user.DisplayName;
                }
            }

            if (!(propertyAccountHistory.User is null))
            {
                var user = userCache.TryGet(propertyAccountHistory.User);
                if (!(user is null))
                {
                    model.CreatedBy = user.DisplayName;
                }

                if (propertyAccountHistory.TypeCode == PropertyAccountHistoryType.Comment.Description && !(user is null))
                {
                    model.CanDelete = _mediator.Send(new CurrentUserCanChangeCommentCreatedBy.Request(user)).Result;
                }
            }

            model.Description = propertyAccountHistory.GetDescription(userCache);
            return model;
        }

        protected override PropertyAccountHistoryModel Handle(Request request)
        {
            return Convert(request.PropertyAccountHistory, request.UserCache);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<PropertyAccountHistoryModel>
        {
            public Request([NotNull] PropertyAccountHistory propertyAccountHistory, [NotNull] UserCache userCache)
            {
                PropertyAccountHistory = propertyAccountHistory;
                UserCache = userCache;
            }

            [NotNull]
            public PropertyAccountHistory PropertyAccountHistory { get; }
            [NotNull]
            public UserCache UserCache { get; }
        }
    }
}