using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Models
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SaleTractUpdateTrackerModel : IUIModel
    {
        public SaleTractUpdateTrackerModel(Sale sale, List<SaleTractModel2> saleTractModels)
        {
            SaleTractModels = saleTractModels;
            Sale = sale;
            SaleEvents = new List<SaleEvent>();
            CaseEvents = new List<CaseEvent>();
        }

        public Sale Sale { get; set; }
        public List<SaleTractModel2> SaleTractModels { get; set; }
        public List<SaleEvent> SaleEvents { get; set; }
        public List<CaseEvent> CaseEvents { get; set; }
    }
}