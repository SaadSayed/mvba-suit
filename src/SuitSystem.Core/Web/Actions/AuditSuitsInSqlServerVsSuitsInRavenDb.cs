using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class AuditSuitsInSqlServerVsSuitsInRavenDb : RequestHandler<AuditSuitsInSqlServerVsSuitsInRavenDb.Request, AuditSuitsInSqlServerVsSuitsInRavenDbModel>
    {
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public AuditSuitsInSqlServerVsSuitsInRavenDb(IRavenDbRepository ravenDbRepository,
            IRepository repository)
        {
            _ravenDbRepository = ravenDbRepository;
            _repository = repository;
        }

        private AuditSuitsInSqlServerVsSuitsInRavenDbModel Audit()
        {
            const int maxResults = 10000;
            var result = new AuditSuitsInSqlServerVsSuitsInRavenDbModel
            {
                MaxResults = maxResults
            };

            var sqlServerSuitControlNumbers = GetSqlServerSuitControlNumbers();
            var ravenDbSuits = GetRavenDbSuitControlNumbers();

            result.CasesNotInRaven = sqlServerSuitControlNumbers.Except(ravenDbSuits.Keys).OrderBy(x => x).ToList();
            result.CasesNotInSqlServer = ravenDbSuits.Keys.Except(sqlServerSuitControlNumbers).OrderBy(x => x).ToList();

            result.TotalInRavenDb = ravenDbSuits.Count;
            result.TotalInSqlServer = sqlServerSuitControlNumbers.Count;

            return result;
        }

        private Dictionary<string, int> GetRavenDbSuitControlNumbers()
        {
            Dictionary<string, int> cases;
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var results = session.Query<SuitCaseSearchIndex.SuitCaseSearchFields, SuitCaseSearchIndex>()
                    .Select(x => new { x.CaseId, x.ControlNumber });

                cases = results.Where(x => x.ControlNumber != null) // *** do not replace != with is check here
                    .ToDictionary(x => x.ControlNumber, x => x.CaseId);
            }

            return cases;
        }

        private HashSet<string> GetSqlServerSuitControlNumbers()
        {
            const string query = "select ControlNumber from [case]";
            var caseControlNumbers = _repository.GetAll<string>(query).ToHashSet();
            return caseControlNumbers;
        }

        protected override AuditSuitsInSqlServerVsSuitsInRavenDbModel Handle(Request request)
        {
            return Audit();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AuditSuitsInSqlServerVsSuitsInRavenDbModel>
        {
        }
    }
}