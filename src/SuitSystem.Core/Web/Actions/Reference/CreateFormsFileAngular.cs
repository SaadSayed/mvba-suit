using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class CreateFormsFileAngular : RequestHandler<CreateFormsFileAngular.Request, SessionModel>
    {
        private readonly IMediator _mediator;
        private readonly ISystemService _systemService;

        [DebuggerStepThrough]
        public CreateFormsFileAngular(
            IMediator mediator,
            ISystemService systemService)
        {
            _mediator = mediator;
            _systemService = systemService;
        }

        private SessionModel SaveToSession(IHaveCreateFormsFileFields request)
        {
            var key = $"FileUpload_{_mediator.CurrentUser().LoginName}_{_systemService.CurrentDateTime.DisplayAs_19760923_UNDERSCORE_211532()}";
            _mediator.Send(new AddEntryToSession.Request(key, request)).Wait();
            var sessionModel = new SessionModel(key)
            {
                Alert = Alert.Success("Saved file details")
            };
            return sessionModel;
        }

        protected override SessionModel Handle(Request request)
        {
            return SaveToSession(request);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SessionModel>, IHaveCreateFormsFileFields
        {
            public string Id { get; set; }
            public string FileName { get; set; }
        }
    }

    public interface IHaveCreateFormsFileFields
    {
        string Id { get; set; }
        string FileName { get; set; }
    }
}