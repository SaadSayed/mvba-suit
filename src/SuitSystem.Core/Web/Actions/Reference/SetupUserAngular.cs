using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class SetupUserAngular : RequestHandler<SetupUserAngular.Request, UserAngularModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupUserAngular(
            IMediator mediator,
            IValidationService validationService)
        {
            _mediator = mediator;
            _validationService = validationService;
        }

        protected override UserAngularModel Handle(Request request)
        {
            var user = new User();
            var userModel = _mediator.Send(new ConvertToUserAngularModel.Request(user, false)).Result;

            userModel.HasImage = false;
            userModel.ImagePath = "";
            var validations = _validationService.For<User, UserAngularModel>().GetValidations(userModel);
            userModel.Validation = new ValidationModel(validations);
            return userModel;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<UserAngularModel>
        {
        }
    }
}