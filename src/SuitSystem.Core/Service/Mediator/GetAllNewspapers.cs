using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetAllNewspapers : RequestHandler<GetAllNewspapers.Request, List<Newspaper>>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<List<Newspaper>>
		{
		}

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllNewspapers(
			IRepository repository)
		{
			_repository = repository;
		}

		protected override List<Newspaper> Handle(Request request)
		{
			return GetNewspapers().ToList();
		}

		private IEnumerable<Newspaper> GetNewspapers()
		{
			return _repository
				.GetAll<Newspaper>();
		}
	}
}