using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetSettingById : RequestHandler<GetSettingById.Request, Setting>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetSettingById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Setting>
		{
			public Request(int settingId)
			{
				SettingId = settingId;
			}

			public int SettingId { get; }
		}

		protected override Setting Handle(Request request)
		{
			return _repository
				.Get<Setting>(request.SettingId);
		}
	}
}