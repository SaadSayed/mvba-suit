using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;

namespace SuitSystem.Core.Service.Mediator
{

	
	[UsedImplicitly]
	public sealed class GetStatesForCountryOrderedByDisplayOrderNumber : RequestHandler<GetStatesForCountryOrderedByDisplayOrderNumber.Request, IOrderedEnumerable<State>>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IOrderedEnumerable<State>>
		{
			public Request(Country country)
			{
				Country = country;
			}

			public Country Country { get; }
		}

		protected override IOrderedEnumerable<State> Handle(Request request)
		{
			var country = request.Country;
			var states = State.GetAll()
				.Where(x => x.Country == country)
				.OrderBy(x => x.DisplayOrder);
			return states;
		}
	}
}