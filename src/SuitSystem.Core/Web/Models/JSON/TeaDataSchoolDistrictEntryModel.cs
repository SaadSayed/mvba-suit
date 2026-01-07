using System;
using System.Collections.Generic;

using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class TeaDataSchoolDistrictEntryModel : IHaveAlert
    {
        public List<TeaEntryModel> BeginningBalances { get; set; } = new List<TeaEntryModel>();
        public List<TeaEntryModel> EndingBalances { get; set; } = new List<TeaEntryModel>();
        public List<TeaEntryModel> DebtServiceCollections { get; set; } = new List<TeaEntryModel>();
        public List<TeaEntryModel> MaintenanceCollections { get; set; } = new List<TeaEntryModel>();
        public List<int> FiscalYears { get; set; } = new List<int>();
        public List<TeaEntryModel> Adjustments { get; set; } = new List<TeaEntryModel>();
        public List<int> TaxYears { get; set; } = new List<int>();
        public int Length { get; set; } = 10;
        public string Comments { get; set; }
        public int CurrentLevy { get; set; }
        public DateTime FiscalDate { get; set; }
        public KeyValue SchoolDistrict { get; set; } = new KeyValue();
        public int TotalAdjustment { get; set; }
        public int TotalBeginningBalance { get; set; }
        public int TotalDebtServiceCollection { get; set; }
        public int TotalEndingBalance { get; set; }
        public int TotalLevy { get; set; }
        public int TotalMaintenanceCollection { get; set; }
        public int Year { get; set; }
        public bool HasPreviousSchoolDistrict { get; set; }
        public bool HasNextSchoolDistrict { get; set; }
        public KeyValue PreviousSchoolDistrict { get; set; } = new KeyValue();
        public KeyValue NextSchoolDistrict { get; set; } = new KeyValue();
        public int PreviousYear { get; set; }
        public bool HasNextYear { get; set; }
        public int NextYear { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}