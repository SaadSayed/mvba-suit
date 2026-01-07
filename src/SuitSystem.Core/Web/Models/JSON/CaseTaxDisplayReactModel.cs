using System.Collections.Generic;

using JetBrains.Annotations;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class CaseTaxDisplayReactModel
    {
        [TsNotNull, NotNull]
        public string BankruptcyCaseId { get; set; } = "";
        [TsNotNull, NotNull]
        public IList<TractTaxDisplayReactModel> Tracts { get; set; } = new List<TractTaxDisplayReactModel>();
    }
}