using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetAllCommonDefendantsForDropDownList : RequestHandler<GetAllCommonDefendantsForDropDownList.Request, IList<CommonDefendantForDropDownList>>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IList<CommonDefendantForDropDownList>>
		{
		}

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllCommonDefendantsForDropDownList(
			IRepository repository)
		{
			_repository = repository;
		}

		protected override IList<CommonDefendantForDropDownList> Handle(Request request)
		{
			var cached = nameof(CommonDefendantForDropDownList)
				.TryGetFromSessionStorage(() => GetCommonDefendants()
					.Select(x => x.MapTo<CommonDefendantForDropDownList>())
					.ToArray());
			return cached;
		}

		private IEnumerable<CommonDefendant> GetCommonDefendants()
		{
			return _repository
				.GetAll<CommonDefendant>();
		}
	}

	public class DomainObjectForDropDownList
	{
		public int Id { get; set; }
		public string Key { get; set; }
	}

	public class CommonDefendantForDropDownList : DomainObjectForDropDownList
	{
		public string Description { get; set; }
		public Capacity Capacity { get; set; }
	}
}