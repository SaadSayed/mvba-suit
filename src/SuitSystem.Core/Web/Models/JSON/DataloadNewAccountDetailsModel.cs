using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Xpertdoc.Extensions;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DataloadNewAccountDetailsModel
    {
        public string AccountNumber { get; set; }
        public string BaseTax => BaseTaxDecimal.FormatAsDollarValue();
        public decimal BaseTaxDecimal { get; set; }
        public string EnterprisePropertyAccountId { get; set; }
        public string OwnerFormatted { get; set; }
        public Owner Owner { get; set; }
        public string TaxYear { get; set; }
    }
}