using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Utilities;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetUserReact : RequestHandler<GetUserReact.Request, ReactResponseModel<UserReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetUserReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private UserReactModel Get(User user)
        {
            var userModel = _mediator.Send(new ConvertToUserReactModel.Request(user)).Result;

            userModel.EFileTexasPassword = _mediator.Send(new DecodeUserPassword.Request(user, user.EFileTexasPassword)).Result;

            var images = _mediator.Send(new GetFileList.Request(Path.Combine(PathUtility.SuitSystemWeb, @"Content\UserImages"), "*.jpg")).Result;
            userModel.HasImage = images.Any(x => x.Contains(user.LoginName));
            userModel.ImagePath = userModel.HasImage ? $"../../Content/UserImages/{user.LoginName}.jpg" : "";
            var attorney = _mediator.TryGetAttorneyResolveAlias(user.Key);
            userModel.Gender = new KeyAndDescriptionReactModel(attorney?.Gender);
            return userModel;
        }

        protected override ReactResponseModel<UserReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<UserReactModel>
                {
                    Alert = alert
                };
            }

            ThreadExtensions.RemoveKey(nameof(MediatorExtensions.TryGetUserAndResolveAlias));
            if (!int.TryParse(request.UserId, out var intId))
            {
                return new ReactResponseModel<UserReactModel>
                {
                    Alert = Alert.GetInvalidIdAlert(request.UserId)
                };
            }
            var user = _mediator.TryGetUserAndResolveAlias(intId, true);
            if (user is null)
            {
                return new ReactResponseModel<UserReactModel>
                {
                    Alert = Alert.GetIdInvalidForTypeAlert<User>(request.UserId)
                };
            }

            return new ReactResponseModel<UserReactModel>(Get(user), Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<UserReactModel>>
        {
            public Request(string userId)
            {
                UserId = userId;
            }

            [TsNotNull, NotNull]
            public string UserId { get; }
        }
    }
}