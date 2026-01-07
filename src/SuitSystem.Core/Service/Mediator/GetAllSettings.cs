using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetAllSettings : RequestHandler<GetAllSettings.Request, List<Setting>>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<List<Setting>>
		{
		}

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllSettings(
			IRepository repository)
		{
			_repository = repository;
		}

		protected override List<Setting> Handle(Request request)
		{
			return GetSettings().ToList();
		}

		private IEnumerable<Setting> GetSettings()
		{
			return _repository
				.GetAll<Setting>();
		}
	}
}