using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Converters;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveSuitCaseTractToRavenDb : RequestHandler<SaveSuitCaseTractToRavenDb.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveSuitCaseTractToRavenDb(
            IRavenDbSaveService ravenDbSaveService,
            IMediator mediator)
        {
            _ravenDbSaveService = ravenDbSaveService;
            _mediator = mediator;
        }

        private Alert Save(Tract tract)
        {
            if (tract.Case is null)
            {
                throw new ArgumentException("Tract must be linked to a suit case");
            }

            if (tract.Id > 0)
            {
                var converted = _mediator.Send(new ConvertDomainTractToRavenSuitCaseTract.Request(tract)).Result;
                _ravenDbSaveService.Save(converted);
                tract.SavedToRavenDb = true;
            }

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Save(request.Tract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(Tract tract)
            {
                Tract = tract;
            }

            public Tract Tract { get; }
        }
    }
}