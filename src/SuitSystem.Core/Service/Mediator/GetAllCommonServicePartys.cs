using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	

	[UsedImplicitly]
	public sealed class GetAllCommonServicePartys : RequestHandler<GetAllCommonServicePartys.Request, IList<CommonServiceParty>>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IList<CommonServiceParty>>
		{
		}
		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllCommonServicePartys(
			IRepository repository)
		{
			_repository = repository;
		}

		protected override IList<CommonServiceParty> Handle(Request request)
		{
			return GetCommonServicePartys().ToList();
		}

		private IEnumerable<CommonServiceParty> GetCommonServicePartys()
		{
			return _repository
				.GetAll<CommonServiceParty>();
		}
	}
}