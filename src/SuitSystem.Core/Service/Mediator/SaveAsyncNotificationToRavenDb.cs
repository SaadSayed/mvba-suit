using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveAsyncNotificationToRavenDb : RequestHandler<SaveAsyncNotificationToRavenDb.Request, Alert>
    {
        private readonly IRavenDbSaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveAsyncNotificationToRavenDb(
            IRavenDbSaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            _saveService.Save(request.Notification);
            return Alert.Success("Notification was successfully saved");
        }

        [System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Alert>
        {
			
            public Request(RavenAsyncNotification notification)
            {
                Notification = notification;
            }

            public RavenAsyncNotification Notification { get; }
        }
    }
}