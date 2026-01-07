using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class SaleCaseModel
    {
        public int Id { get; set; }
        public string CaseDescription { get; set; }
        public List<TractModel> SaleTracts { get; set; } = new List<TractModel>();
        public bool Selected { get; set; }
    }
}