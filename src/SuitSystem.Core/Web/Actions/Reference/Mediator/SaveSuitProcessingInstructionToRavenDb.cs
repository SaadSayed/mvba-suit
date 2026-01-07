using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
	[UsedImplicitly]
	public sealed class SaveSuitProcessingInstructionToRavenDb : RequestHandler<SaveSuitProcessingInstructionToRavenDb.Request, Notification>
	{
		private readonly IRavenDbSaveService _ravenDbSaveService;

		[System.Diagnostics.DebuggerStepThrough]
		public SaveSuitProcessingInstructionToRavenDb(
			IRavenDbSaveService ravenDbSaveService)
		{
			_ravenDbSaveService = ravenDbSaveService;
		}
		
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Notification>
		{
			public Request(SuitProcessingInstruction suitProcessingInstruction)
			{
				SuitProcessingInstruction = suitProcessingInstruction;
			}

			public SuitProcessingInstruction SuitProcessingInstruction { get; }
		}

		protected override Notification Handle(Request request)
		{
			var suitProcessingInstruction = request.SuitProcessingInstruction;
			_ravenDbSaveService.Save(suitProcessingInstruction);
			return Notification.Empty;
		}
	}
}