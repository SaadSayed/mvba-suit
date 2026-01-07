using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;

namespace SuitSystem.Core.Persistence
{
    public class DeleteCitationNonQuery : INonQuery
    {
        private readonly int _citationId;

        public DeleteCitationNonQuery(int citationId)
        {
            _citationId = citationId;
            SqlQuery = "delete from Citation where id = " + citationId;
        }

        public void Execute(IRepository repository)
        {
            repository.Delete(new Citation { Id = _citationId });
        }

        public string SqlQuery { get; }
    }
}