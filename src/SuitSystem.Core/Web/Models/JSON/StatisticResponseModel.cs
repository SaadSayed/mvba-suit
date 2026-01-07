using System.Collections.Generic;

using SuitSystem.Core.Service.Statistics;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class StatisticResponseModel : IHaveAlert
    {
        public IList<StatisticResultsModel> ReSaleStatisticResultsSummary { get; set; } = new List<StatisticResultsModel>();
        public IList<StatisticResultsModel> SaleStatisticResultsSummary { get; set; } = new List<StatisticResultsModel>();
        public IList<StatisticResultsModel> BankruptcyDocumentStatisticResultsDetail { get; set; } = new List<StatisticResultsModel>();
        public IList<StatisticResultsModel> BankruptcyStatusStatisticResultsDetail { get; set; } = new List<StatisticResultsModel>();
        public IList<StatisticResultsModel> SuitStatisticResultsDetail { get; set; } = new List<StatisticResultsModel>();
        public IList<StatisticResultsModel> BankruptcyStatisticResultsSummary { get; set; } = new List<StatisticResultsModel>();
        public List<StatisticResultsModel> SuitStatisticResultsSummary { get; set; } = new List<StatisticResultsModel>();
        public MassMailStatisticsModel MassMailStatisticResultsSummary { get; set; } = new MassMailStatisticsModel();
        public MassMailStatisticsModel MassMailStatisticResultsDetail { get; set; } = new MassMailStatisticsModel();
        public bool HasResults { get; set; }

        public Alert Alert { get; set; } = Alert.Success("");
    }
}