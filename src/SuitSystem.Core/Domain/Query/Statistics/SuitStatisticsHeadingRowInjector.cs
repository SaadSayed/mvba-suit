using System.Collections.Generic;

using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Query.Statistics
{
	public interface ISuitStatisticsHeadingRowInjector
	{
		IEnumerable<StatisticDto> InjectHeadingRows(IEnumerable<StatisticDto> items);
	}

	[UsedImplicitly]
	public class SuitStatisticsHeadingRowInjector : ISuitStatisticsHeadingRowInjector
	{
		private readonly ISuitStatisticsSorter _suitStatisticsSorter;

		[System.Diagnostics.DebuggerStepThrough]
		public SuitStatisticsHeadingRowInjector(
			ISuitStatisticsSorter suitStatisticsSorter)
		{
			_suitStatisticsSorter = suitStatisticsSorter;
		}

		public IEnumerable<StatisticDto> InjectHeadingRows(IEnumerable<StatisticDto> items)
		{
			var previousSection = StatisticReportSection.None;
			foreach (var statisticDto in items)
			{
				var section = _suitStatisticsSorter.GetSectionSortKey(statisticDto);
				if (section != previousSection)
				{
					previousSection = section;
					yield return new StatisticDto
						             {
							             IsHeading = true,
										 Section = section
						             };
				}
				yield return statisticDto;
			}
		}
	}
}