using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetAllSchoolDistricts : RequestHandler<GetAllSchoolDistricts.Request, List<SchoolDistrict>>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<List<SchoolDistrict>>
		{
		}

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllSchoolDistricts(
			IRepository repository)
		{
			_repository = repository;
		}

		protected override List<SchoolDistrict> Handle(Request request)
		{
			return GetSchoolDistricts().ToList();
		}

		private IEnumerable<SchoolDistrict> GetSchoolDistricts()
		{
			return _repository
				.GetAll<SchoolDistrict>();
		}
	}
}