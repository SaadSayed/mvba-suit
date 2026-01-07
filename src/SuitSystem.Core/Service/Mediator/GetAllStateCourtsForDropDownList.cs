using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetAllStateCourtsForDropDownList : RequestHandler<GetAllStateCourtsForDropDownList.Request, IList<StateCourtForDropDownList>>
	{

		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllStateCourtsForDropDownList(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		protected override IList<StateCourtForDropDownList> Handle(Request request)
		{
            var toReturn = nameof(StateCourtForDropDownList)
				.TryGetFromSessionStorage<IList<StateCourtForDropDownList>>(() => _mediator.GetAllStateCourts(true) // so it isn't missing from cached
                    .Where(x=>request.ShowZeroDistrictCourt || x.ShouldShowOnNonCourtListOrEditPage())
                    .Select(GetStateCourtForDropDownList)
					.ToArray());
			return toReturn;

            StateCourtForDropDownList GetStateCourtForDropDownList(StateCourt source)
            {
                var dest = source.MapTo<StateCourtForDropDownList>();
                dest.CourtDescription = source.GetCourtDescription();
                return dest;
            }
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IList<StateCourtForDropDownList>>
        {
            public bool ShowZeroDistrictCourt { get; }

            public Request(bool showZeroDistrictCourt = false)
            {
                ShowZeroDistrictCourt = showZeroDistrictCourt;
            }
        }
    }

	public class StateCourtForDropDownList : DomainObjectForDropDownList
	{
		public string CourtNumber { get; set; }
		public string CourtDescription { get; set; }
		public bool Inactive { get; set; }
	}
}