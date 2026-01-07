using SuitSystem.Core.Service.Statistics;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class MassMailStatisticsModel
    {
        public StatisticResultsModel MassMailStatisticResults { get; set; } = new StatisticResultsModel();
        public bool HasStats { get; set; }
    }
}