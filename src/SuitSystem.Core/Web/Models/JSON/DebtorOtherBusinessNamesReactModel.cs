using System.Collections.Generic;

using JetBrains.Annotations;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class DebtorOtherBusinessNamesReactModel
    {
        [TsNotNull, NotNull]
        public string BankruptcyCaseId { get; set; } = "";
        [TsNotNull, NotNull]
        public IList<string> DBAs { get; set; } = new List<string>();
        [TsNotNull, NotNull]
        public IList<string> FDBAs { get; set; } = new List<string>();
    }
}