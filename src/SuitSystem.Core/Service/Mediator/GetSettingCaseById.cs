using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetSettingCaseById : RequestHandler<GetSettingCaseById.Request, SettingCase>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetSettingCaseById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<SettingCase>
		{
			public Request(int settingCaseId)
			{
				SettingCaseId = settingCaseId;
			}

			public int SettingCaseId { get; }
		}

		protected override SettingCase Handle(Request request)
		{
			return _repository
				.Get<SettingCase>(request.SettingCaseId);
		}
	}
}