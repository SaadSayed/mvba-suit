using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Utilities.Json;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ExportWorkOrdersAngular : RequestHandler<ExportWorkOrdersAngular.Request, Alert>
    {
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ExportWorkOrdersAngular(
            IRavenDbRepository ravenDbRepository, 
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private Alert Export()
        {
            IList<RavenWorkOrder> items;
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = _ravenDbRepository.Query<RavenWorkOrder, WorkOrdersByJurisdictionIndex>(session);
                items = session.GetAllFrom(query).ToList();
            }

            var tempPath = _mediator.Send(new GetTempPath.Request()).Result;

            foreach (var item in items)
            {
                var path = Path.Combine(tempPath,"WorkOrder_"+ item.Number + ".json");
                JsonReaderWriter.SerializeToFile(item, path);
            }

            return Alert.Success(items.Count+" WorkOrders were exported to: "+tempPath);
        }

        protected override Alert Handle(Request request)
        {
            return Export();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
        }
    }
}