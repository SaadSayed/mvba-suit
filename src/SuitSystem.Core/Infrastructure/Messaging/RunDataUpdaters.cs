using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;

namespace SuitSystem.Core.Infrastructure.Messaging
{
    [UsedImplicitly]
    public sealed class RunDataUpdaters : RequestHandler<RunDataUpdaters.Request>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRavenDataUpdater[] _updaters;

        [System.Diagnostics.DebuggerStepThrough]
        public RunDataUpdaters(
            IRepository repository,
            IUnitOfWork unitOfWork,
            IEnumerable<IRavenDataUpdater> updaters,
            IMediator mediator)
        {
            _updaters = updaters.ToArray();
            _mediator = mediator;
            _unitOfWork = unitOfWork;
            _repository = repository;
        }

        public void Run()
        {
            var updaterNumber = 0;
            foreach (var updater in _updaters.OrderBy(x => x.GetType().Name))
            {
                updaterNumber++;
                var updaterName = updater.GetType().Name;
                var dataUpdaterHistory = _repository.TryGet(new GetDatabaseScriptByFileNameQuery(updaterName));
                if (!(dataUpdaterHistory is null) && !updater.CanBeReRun)
                {
                    continue;
                }

                dataUpdaterHistory = new DatabaseScript
                {
                    FileName = updaterName,
                    Hash = updaterNumber.ToString(),
                    DateExecuted = _mediator.CurrentDateTime()
                };

                Console.WriteLine("running " + updaterName);
                updater.Update();
                _repository.Save(dataUpdaterHistory);
                _unitOfWork.Commit(true);
            }
        }

        protected override void Handle(Request request)
        {
            Run();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
        }
    }
}