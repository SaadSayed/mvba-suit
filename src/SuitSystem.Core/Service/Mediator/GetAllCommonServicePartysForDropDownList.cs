using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetAllCommonServicePartysForDropDownList : RequestHandler<GetAllCommonServicePartysForDropDownList.Request, IList<CommonServicePartyForDropDownList>>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IList<CommonServicePartyForDropDownList>>
		{
		}
		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllCommonServicePartysForDropDownList(
			IRepository repository)
		{
			_repository = repository;
		}

		protected override IList<CommonServicePartyForDropDownList> Handle(Request request)
		{
			var cached = nameof(CommonServicePartyForDropDownList)
				.TryGetFromSessionStorage<IList<CommonServicePartyForDropDownList>>(() => GetCommonServicePartys()
					.Select(x => x.MapTo<CommonServicePartyForDropDownList>())
					.ToArray());
			return cached;
		}

		private IEnumerable<CommonServiceParty> GetCommonServicePartys()
		{
			return _repository
				.GetAll<CommonServiceParty>();
		}
	}

	public class CommonServicePartyForDropDownList : DomainObjectForDropDownList
	{
		public string Description { get; set; }
	}

}