using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveStatisticToSqlServer : RequestHandler<SaveStatisticToSqlServer.Request, Alert>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveStatisticToSqlServer(
            IRepository repository)
        {
            _repository = repository;
        }

        protected override Alert Handle(Request request)
        {
            _repository
                .Save(request.Statistic);
            return Alert.Empty();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(Statistic statistic)
            {
                Statistic = statistic;
            }

            public Statistic Statistic { get; }
        }
    }
}