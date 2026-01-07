using System.Collections.Generic;

using JetBrains.Annotations;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class TractTaxReactModel
    {
        public int Id { get; set; }
        [NotNull]
        public string AccountNumber { get; set; } = "";
        [NotNull]
        public string PropertyDescription { get; set; } = "";
        [NotNull]
        public string Description { get; set; } = "";
        [NotNull]
        public IList<PropertyAccountTaxReactModel> PropertyAccounts { get; set; } = new List<PropertyAccountTaxReactModel>();
    }
    
    [ExportTsInterface]
    public class TractTaxDisplayReactModel
    {
        [TsNotNull, NotNull]
        public string AccountNumber { get; set; } = "";
        [TsNotNull, NotNull]
        public string Description { get; set; } = "";
        [TsNotNull, NotNull]
        public IList<PropertyAccountTaxDisplayReactModel> PropertyAccounts { get; set; } = new List<PropertyAccountTaxDisplayReactModel>();
        public bool CanUpdateTaxes { get; set; }
        public string Id { get; set; }
    }
}