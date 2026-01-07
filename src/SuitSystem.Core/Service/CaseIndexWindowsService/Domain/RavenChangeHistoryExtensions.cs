using System.Collections.Generic;
using System.Linq;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	public static class RavenChangeHistoryExtensions
	{
		public static void Add(this IList<RavenChangeHistory> currentHistory, string description, IMediator mediator)
		{
			currentHistory.Add(new RavenChangeHistory
			{
				ByUserKey = mediator.CurrentUser().Key,
				ControlNumber = GetNewHistoryControlNumber(currentHistory),
				Description = description,
				EventDate = mediator.CurrentDateTime()
			});
		}

		private static string GetNewHistoryControlNumber(IEnumerable<RavenChangeHistory> currentHistory)
		{
			var currentHistoryControlNumbers = currentHistory.Select(x => x.ControlNumber).ToHashSet();
			string controlNumber;
			do
			{
				controlNumber = GetNewControlNumber.CreateRandomControlNumber();
			} while (currentHistoryControlNumbers.Contains(controlNumber));

			return controlNumber;
		}
	}
}