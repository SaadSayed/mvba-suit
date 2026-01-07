using System;

using JetBrains.Annotations;

// ReSharper disable once RedundantUsingDirective
using log4net;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Converters;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveSuitCaseDefendantToRavenDb : RequestHandler<SaveSuitCaseDefendantToRavenDb.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveSuitCaseDefendantToRavenDb(
            IRavenDbSaveService ravenDbSaveService,
            IMediator mediator)
        {
            _ravenDbSaveService = ravenDbSaveService;
            _mediator = mediator;
        }

        private Alert Save(Defendant defendant)
        {
            if (defendant.Case is null)
            {
                throw new ArgumentException("Defendant must be linked to a suit case");
            }

            if (defendant.Id > 0)
            {
                var converted = _mediator.Send(new ConvertDomainDefendantToRavenSuitCaseDefendant.Request(defendant)).Result;
                _ravenDbSaveService.Save(converted);
                defendant.SavedToRavenDb = true;
            }

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Save(request.Defendant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(Defendant defendant)
            {
                Defendant = defendant;
            }

            public Defendant Defendant { get; }
        }
    }
}