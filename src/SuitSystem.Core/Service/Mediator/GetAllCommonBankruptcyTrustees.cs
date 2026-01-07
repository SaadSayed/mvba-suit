using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetAllCommonBankruptcyTrustees : RequestHandler<GetAllCommonBankruptcyTrustees.Request, List<CommonBankruptcyTrustee>>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllCommonBankruptcyTrustees(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<List<CommonBankruptcyTrustee>>
		{
		}

		protected override List<CommonBankruptcyTrustee> Handle(Request request)
		{
			return GetCommonBankruptcyTrustees().ToList();
		}

		private IEnumerable<CommonBankruptcyTrustee> GetCommonBankruptcyTrustees()
		{
			return _repository
				.GetAll<CommonBankruptcyTrustee>();
		}
	}
}