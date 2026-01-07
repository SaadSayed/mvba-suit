using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class AddAmountModel : IHaveAlert
    {
        public List<TractCoPlaintiffAmountModel2> Amounts { get; set; } = new List<TractCoPlaintiffAmountModel2>();
        public int TractCoPlaintiffId { get; set; }
        public int Year { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}