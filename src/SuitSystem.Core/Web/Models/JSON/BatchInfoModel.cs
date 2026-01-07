using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class BatchInfoModel : IHaveAlert
    {
        public List<string> EnterprisePropertyAccountIds { get; set; } = new List<string>();
        public List<PropertyAccountWithBatchModel> BatchPropertyAccounts { get; set; } = new List<PropertyAccountWithBatchModel>();
        public Alert Alert { get; set; } = Alert.Success("");
    }
}