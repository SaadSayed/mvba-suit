using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    public class AuditSuitsInSqlServerVsSuitsInRavenDbModel : IHaveAlert
    {
        public List<string> CasesNotInRaven { get; set; } = new List<string>();
        public List<string> CasesNotInSqlServer { get; set; } = new List<string>();
        public int TotalInRavenDb { get; set; }
        public int TotalInSqlServer { get; set; }
        public int MaxResults { get; set; }

        public Alert Alert { get; set; } = Alert.Success("");
    }
}