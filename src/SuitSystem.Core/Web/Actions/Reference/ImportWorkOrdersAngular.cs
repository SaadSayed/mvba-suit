using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Utilities.Json;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ImportWorkOrdersAngular : RequestHandler<ImportWorkOrdersAngular.Request, Alert>
    {
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IMediator _mediator;
        private readonly IFileSystemService _fileSystemService;

        [System.Diagnostics.DebuggerStepThrough]
        public ImportWorkOrdersAngular(
            IRavenDbRepository ravenDbRepository, 
            IMediator mediator,
            IFileSystemService fileSystemService)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
            _fileSystemService = fileSystemService;
        }

        private Alert Export()
        {

            var tempPath = _mediator.Send(new GetTempPath.Request()).Result;
            var files = _fileSystemService.GetFiles(tempPath, "WorkOrder_*.json");
            if (files.Length == 0)
            {
                return Alert.Warning("There are no WorkOrder files in: "+tempPath, 422);
            }

            foreach (var set in files.InSetsOf(100))
            {
                using (var session = _ravenDbRepository.OpenSessionForUpdate)
                {
                    foreach (var file in set)
                    {
                        try
                        {
                            var item = JsonReaderWriter.DeserializeFromJsonFile<RavenWorkOrder>(file);
                            session.Store(item);
                        }
                        catch (Exception exception)
                        {
                            return Alert.Failure(exception.Message + " loading " + file, 500);
                        }
                    }
                    session.SaveChanges("import Work Orders");
                }
            }

            return Alert.Success(files.Length+" WorkOrders were imported.");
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