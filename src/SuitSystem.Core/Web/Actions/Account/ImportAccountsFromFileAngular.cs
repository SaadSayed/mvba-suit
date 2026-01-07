using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class ImportAccountsFromFileAngular : RequestHandler<ImportAccountsFromFileAngular.Request, SessionModel>
    {
        private readonly IMediator _mediator;
        private readonly ISystemService _systemService;

        [DebuggerStepThrough]
        public ImportAccountsFromFileAngular(
            IMediator mediator,
            ISystemService systemService)
        {
            _mediator = mediator;
            _systemService = systemService;
        }

        protected override SessionModel Handle(Request request)
        {
            var key = $"ImportAccounts_{_mediator.CurrentUser().LoginName}_{_systemService.CurrentDateTime.DisplayAs_19760923_UNDERSCORE_211532()}";
            _mediator.Send(new AddEntryToSession.Request(key, request.Model)).Wait();
            var sessionModel = new SessionModel(key)
            {
                Alert = Alert.Success("Saved file details")
            };
            return sessionModel;
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SessionModel>
        {
            public Request(ImportAccountsModel model)
            {
                Model = model;
            }

            public ImportAccountsModel Model { get; }
        }
    }
}