using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetAllStateCourts : RequestHandler<GetAllStateCourts.Request, IList<StateCourt>>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllStateCourts(
			IRepository repository)
		{
			_repository = repository;
		}

		protected override IList<StateCourt> Handle(Request request)
        {
            var stateCourts = GetStateCourts();
            if (!request.ShowZeroDistrictCourt)
            {
                stateCourts = stateCourts.Where(x => x.ShouldShowOnNonCourtListOrEditPage());
            }
            return stateCourts.ToList();
        }

		private IEnumerable<StateCourt> GetStateCourts()
		{
			return _repository
				.GetAll<StateCourt>();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IList<StateCourt>>
        {
            public bool ShowZeroDistrictCourt { get; }

            public Request(bool showZeroDistrictCourt = false)
            {
                ShowZeroDistrictCourt = showZeroDistrictCourt;
            }
        }
    }
}