using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveEFileTexasSettingsToSqlServer : RequestHandler<SaveEFileTexasSettingsToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveEFileTexasSettingsToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            return _saveService
                .Save(request.EFileTexasSettings);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(EFileTexasSettings eFileTexasSettings)
            {
                EFileTexasSettings = eFileTexasSettings;
            }

            public EFileTexasSettings EFileTexasSettings { get; }
        }
    }
}