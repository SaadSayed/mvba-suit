using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetCurrentCalculationMonth : RequestHandler<GetCurrentCalculationMonth.Request, string>
	{

		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public GetCurrentCalculationMonth(
			IMediator mediator)
		{
			_mediator = mediator;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<string>
		{

		}

		protected override string Handle(Request request)
		{
			return Get();
		}

		private string Get()
		{
			var date = _mediator.CurrentDateTime();
			return _mediator.Send(new GetMonthAndYearFormattedAs_MM_SLASH_YYYY.Request(date.Month, date.Year)).Result;
		}

	}
}