using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using NHibernate.Exceptions;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.LastActions;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Service.UpdateRavenDbTaxes
{

	[UsedImplicitly]
	public sealed class UpdateRavenDbTaxesAsync : RequestHandler<UpdateRavenDbTaxesAsync.Request,Notification<ResultType>>
	{
		private static readonly ILog developerLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);

		private readonly IRavenDbMessageRepository _ravenDbMessageRepository;
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public UpdateRavenDbTaxesAsync(
			IUnitOfWork unitOfWork,
			IRavenDbMessageRepository ravenDbMessageRepository,
			IMediator mediator)
		{
			_ravenDbMessageRepository = ravenDbMessageRepository;
			_mediator = mediator;
			_unitOfWork = unitOfWork;
		}
		
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IHaveMessagePriority
        {
            public MessagePriority Priority => MessagePriority.UpdateRavenDbTaxesAsync;
			public Request(bool forNextMonth = true)
			{
				ForNextMonth = forNextMonth;
			}

			public bool Automatic { get; set; }
			public int? JurisdictionId { get; set; }
			public bool ForNextMonth { get; set; }
		}
		protected override Notification<ResultType> Handle(Request request)
		{
			try
			{
				EnqueueMessages(request.ForNextMonth);
				_unitOfWork.Rollback();
				return new Notification<ResultType>
				{
					Item = ResultType.Processed
				};
			}
			catch (GenericADOException exception)
			{
				developerLogger.Error("Caught Exception in "+GetType().Name, exception);

				_unitOfWork.Reinitialize();
				return new Notification<ResultType>
				{
					Item = ResultType.DelayProcessing
				};
			}
		}

		private Notification EnqueueMessages(bool forNextMonth)
		{
			var jurisdictionsToUpdate = _mediator
				.GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName()
				.Where(x => !(x.DataLoadFileName is null) || !(x.OneOffDataLoadFileName is null))
				.OrderBy(x=>x.JurisdictionCode)
				.ToArray();

			foreach (var jurisdiction in jurisdictionsToUpdate)
			{
				var message = new RecalculateTaxesForJurisdictionOrSubjurisdictionAsync.Request(jurisdiction.JurisdictionCode, forNextMonth: forNextMonth);
				_ravenDbMessageRepository.Save(message,
					"system",
					optionalFileName:nameof(RecalculateTaxesForJurisdictionOrSubjurisdictionAsync)+"_"+jurisdiction.Key);
			}
			return Notification.Empty;
		}
	}
}