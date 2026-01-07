using System;
using System.Collections.Generic;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class PriorSaleAngularModel : IHaveValidation, IHaveAlert, IAmValidatable
    {
        public int TractId { get; set; }
        [RequiresNonNullValueForPersistence]
        public DateTime? AddSaleDate { get; set; }
        [RequiresNonNullValueForPersistence]
        public string AddTrustee { get; set; }
        public List<SaleTractListItemModel> SaleTracts { get; set; } = new List<SaleTractListItemModel>();
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}