using System;
using System.Collections.Generic;
using System.Linq;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Web.Models
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class TeaDataSchoolDistrictEntry
    {
        public IReadOnlyList<TeaData> Entries { get; set; }
        [RequiresNonNullValueForPersistence]
        public DateTime FiscalYearEndingDate { get; set; }
        public SchoolDistrict SchoolDistrict { get; set; }
        public string Comments { get; set; }

        public int GetAdjustmentFor(int year)
        {
            return GetTeaDataForYearAndType(year, TeaDataType.Adjustment);
        }

        public int GetBeginningBalanceFor(int year)
        {
            return GetTeaDataForYearAndType(year, TeaDataType.BeginningBalance);
        }

        public int GetCurrentLevyFor(int year)
        {
            return GetTeaDataForYearAndType(year, TeaDataType.Levy);
        }

        public int GetDebtServiceCollectionFor(int year)
        {
            return GetTeaDataForYearAndType(year, TeaDataType.DebtServiceCollection);
        }

        public int GetEndingBalanceFor(int year)
        {
            return GetTeaDataForYearAndType(year, TeaDataType.EndingBalance);
        }

        public int GetMaintenanceCollectionFor(int year)
        {
            return GetTeaDataForYearAndType(year, TeaDataType.MaintenanceCollection);
        }

// ReSharper disable once SuggestBaseTypeForParameter
        private int GetTeaDataForTotalType(TeaDataType teaDataType)
        {
            var firstOrDefault = Entries.FirstOrDefault(x => x.Type == teaDataType.Key);
            return firstOrDefault?.Amount ?? 0;
        }

// ReSharper disable once SuggestBaseTypeForParameter
        private int GetTeaDataForYearAndType(int year, TeaDataType teaDataType)
        {
            var firstOrDefault = Entries.FirstOrDefault(x => x.Year == year && x.Type == teaDataType.Key);
            return firstOrDefault?.Amount ?? 0;
        }

        public int GetTotalAdjustment()
        {
            return GetTeaDataForTotalType(TeaDataType.TotalAdjustment);
        }

        public int GetTotalBeginningBalance()
        {
            return GetTeaDataForTotalType(TeaDataType.TotalBeginningBalance);
        }

        public int GetTotalDebtServiceCollection()
        {
            return GetTeaDataForTotalType(TeaDataType.TotalDebtServiceCollection);
        }

        public int GetTotalEndingBalance()
        {
            return GetTeaDataForTotalType(TeaDataType.TotalEndingBalance);
        }

        public int GetTotalLevy()
        {
            return GetTeaDataForTotalType(TeaDataType.TotalLevy);
        }

        public int GetTotalMaintenanceCollection()
        {
            return GetTeaDataForTotalType(TeaDataType.TotalMaintenanceCollection);
        }
    }
}