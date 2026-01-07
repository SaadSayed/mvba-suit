using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class GetAllEFileTexasSettings : RequestHandler<GetAllEFileTexasSettings.Request, List<EFileTexasSettings>>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetAllEFileTexasSettings(
            IRepository repository)
        {
            _repository = repository;
        }

        private IEnumerable<EFileTexasSettings> GetEFileTexasSettings()
        {
            return _repository
                .GetAll<EFileTexasSettings>();
        }

        protected override List<EFileTexasSettings> Handle(Request request)
        {
            return GetEFileTexasSettings().ToList();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<EFileTexasSettings>>
        {
        }
    }
}