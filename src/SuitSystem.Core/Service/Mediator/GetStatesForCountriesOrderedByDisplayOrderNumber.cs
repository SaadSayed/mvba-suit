using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;

namespace SuitSystem.Core.Service.Mediator
{

	
	[UsedImplicitly]
	public sealed class GetStatesForCountriesOrderedByDisplayOrderNumber : RequestHandler<GetStatesForCountriesOrderedByDisplayOrderNumber.Request, IOrderedEnumerable<State>>
	{

		protected override IOrderedEnumerable<State> Handle(Request request)
		{
			var countries = request.Countries.Where(x=>!(x is null)).ToHashSet();
            if (countries.Count == 0)
            {
                countries.Add(Country.UnitedStates);
            }
			var states = State.GetAll()
				.Where(x => countries.Contains(x.Country))
				.OrderBy(x => x.DisplayOrder);
			return states;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IOrderedEnumerable<State>>
        {
            public Request(params Country[] countries)
            {
                Countries = countries;
            }

            public IList<Country> Countries { get; }
        }
    }
}