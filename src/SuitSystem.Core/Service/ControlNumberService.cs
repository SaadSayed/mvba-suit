using System.Linq;

using JetBrains.Annotations;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Service
{
    public interface IControlNumberService
    {
        string GetUniqueControlNumber<T, TIndex>()
            where T : IHaveControlNumber
            where TIndex : AbstractIndexCreationTask, new();
    }

    [UsedImplicitly]
    public class ControlNumberService : IControlNumberService
    {
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public ControlNumberService(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        public string GetUniqueControlNumber<T, TIndex>()
            where T : IHaveControlNumber
            where TIndex : AbstractIndexCreationTask, new()
        {
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var batchQuery = session.Query<T, TIndex>();
                var batches = session.GetAllFrom(batchQuery).ToList();
                var controlNumbers = batches.Select(x => x.ControlNumber).Distinct().ToList();
                var controlNumber = GetNewControlNumber.CreateRandomControlNumber();
                while (controlNumbers.Any(x => x == controlNumber))
                {
                    controlNumber = GetNewControlNumber.CreateRandomControlNumber();
                }

                return controlNumber;
            }
        }
    }
}