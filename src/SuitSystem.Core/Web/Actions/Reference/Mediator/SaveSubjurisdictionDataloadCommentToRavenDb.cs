using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
	[UsedImplicitly]
	public sealed class SaveSubjurisdictionDataloadCommentToRavenDb : RequestHandler<SaveSubjurisdictionDataloadCommentToRavenDb.Request, Notification>
	{
		private readonly IRavenDbSaveService _ravenDbSaveService;

		[System.Diagnostics.DebuggerStepThrough]
		public SaveSubjurisdictionDataloadCommentToRavenDb(
			IRavenDbSaveService ravenDbSaveService)
		{
			_ravenDbSaveService = ravenDbSaveService;
		}
		
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Notification>
		{
			public Request(SubjurisdictionDataloadComment subjurisdictionDataloadComment)
			{
				SubjurisdictionDataloadComment = subjurisdictionDataloadComment;
			}

			public SubjurisdictionDataloadComment SubjurisdictionDataloadComment { get; }
		}

		protected override Notification Handle(Request request)
		{
			var subjurisdictionDataloadComment = request.SubjurisdictionDataloadComment;
			_ravenDbSaveService.Save(subjurisdictionDataloadComment);
			return Notification.Empty;
		}
	}
}