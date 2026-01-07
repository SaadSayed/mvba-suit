using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetSettingEventById : RequestHandler<GetSettingEventById.Request, SettingEvent>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetSettingEventById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<SettingEvent>
		{
			public Request(int settingEventId)
			{
				SettingEventId = settingEventId;
			}

			public int SettingEventId { get; }
		}

		protected override SettingEvent Handle(Request request)
		{
			return _repository
				.Get<SettingEvent>(request.SettingEventId);
		}
	}
}