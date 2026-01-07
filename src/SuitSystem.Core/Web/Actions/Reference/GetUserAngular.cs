using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Utilities;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetUserAngular : RequestHandler<GetUserAngular.Request, UserAngularModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public GetUserAngular(
            IMediator mediator,
            IValidationService validationService)
        {
            _mediator = mediator;
            _validationService = validationService;
        }

        private UserAngularModel Edit(User user)
        {
            var userModel = _mediator.Send(new ConvertToUserAngularModel.Request(user, false)).Result;

            userModel.EFileTexasPassword = _mediator.Send(new DecodeUserPassword.Request(user, user.EFileTexasPassword)).Result;

            var images = _mediator.Send(new GetFileList.Request(Path.Combine(PathUtility.SuitSystemWeb, @"Content\UserImages"), "*.jpg")).Result;
            userModel.HasImage = images.Any(x => x.Contains(user.LoginName));
            userModel.ImagePath = userModel.HasImage ? $"../../Content/UserImages/{user.LoginName}.jpg" : "";
            var attorney = _mediator.TryGetAttorneyResolveAlias(user.Key);
            userModel.Gender = _mediator.Send(new GetGenderDropDownList.Request(attorney?.Gender)).Result;
            var validations = _validationService.For<User, UserAngularModel>().GetValidations(userModel);
            userModel.Validation = new ValidationModel(validations);
            return userModel;
        }

        protected override UserAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new UserAngularModel
                {
                    Alert = alert
                };
            }

            ThreadExtensions.RemoveKey(nameof(MediatorExtensions.TryGetUserAndResolveAlias));
            if (!int.TryParse(request.UserId, out var intId))
            {
                return new UserAngularModel
                {
                    Alert = Alert.GetInvalidIdAlert(request.UserId)
                };
            }
            var user = _mediator.TryGetUserAndResolveAlias(intId, true);
            if (user is null)
            {
                return new UserAngularModel
                {
                    Alert = Alert.GetIdInvalidForTypeAlert<User>(request.UserId)
                };
            }
            return Edit(user);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<UserAngularModel>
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