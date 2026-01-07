using JetBrains.Annotations;

using MediatR;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetMonthAndYearFormattedAs_MM_SLASH_YYYY : RequestHandler<GetMonthAndYearFormattedAs_MM_SLASH_YYYY.Request, string>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<string>
		{
			public Request(int month, int year)
			{
				Month = month;
				Year = year;
			}

			public int Month { get; }
			public int Year { get; }
		}

		protected override string Handle(Request request)
		{
			return Get(
				request.Month,
				request.Year);
		}

		private static string Get(int month, int year)
		{
			return $"{month:D2}/{year}";
		}

	}
}