using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class AddTaxRecordModel : IHaveAlert
    {
        public List<TaxRecordAngularModel> TaxRecords { get; set; } = new List<TaxRecordAngularModel>();
        public int PropertyAccountId { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}