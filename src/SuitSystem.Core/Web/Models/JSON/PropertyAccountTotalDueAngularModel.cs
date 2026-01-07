using JetBrains.Annotations;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class PropertyAccountTotalDueAngularModel : IHaveAlert
    {
        public TaxRecordAngularModel TaxRecord { get; set; }
        public TaxRecordAngularModel SubTotal { get; set; }
        public TaxRecordAngularModel Total { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }

    /// <summary>
    /// this exists because TypeScript throws an error when we simply return ReactResponseModel&lt;string&gt;:
    /// src/TypeScript/BankruptcyPropertyAccountsReactController.CalculateTotalDue.response.ts(8,37): error TS2368: Type parameter name cannot be 'string'.
    /// </summary>
    [ExportTsInterface]
    public class PropertyAccountTotalDueReactModel
    {
        [TsNotNull, NotNull]
        public string TotalDue { get; set; } = "0";
    }
}