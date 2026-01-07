using System;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using NHibernate.Exceptions;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain.Converters;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Service.LastActions;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Service.PostDocumentGenerationEvents
{

	[UsedImplicitly]
	public sealed class UpdateJudgmentEventRecordAsync : RequestHandler<UpdateJudgmentEventRecordAsync.Request, Notification<ResultType>>
    {
        private static readonly ILog aeridyAndDeveloperLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
		private readonly IRepository _repository;
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public UpdateJudgmentEventRecordAsync(
			IUnitOfWork unitOfWork,
			IRepository repository,
			IMediator mediator)
		{
			_repository = repository;
			_mediator = mediator;
			_unitOfWork = unitOfWork;
		}

        private Notification Execute(Request request)
		{
			var @case = _mediator.GetSuitCase(request.CaseId);
			var createdBy = _mediator.GetUserAndResolveAlias(request.CreatedById);
			var documentType = DocumentType.GetFor(request.DocumentType);
			var judgment = _mediator.GetSetting(request.SettingId);
// ReSharper disable once AssignNullToNotNullAttribute
			var judgmentEvent = _mediator.Send(new ConvertToSettingEvent.Request(createdBy, request.CreateDate, judgment, documentType, request.Details, @case.Id)).Result;
			var result = _mediator.SaveToSqlServer(judgmentEvent);
			if (!result.IsSuccess())
			{
				var message = $"Failed to record {judgmentEvent.Event.GetSettingEventDescription(documentType.Description)} for Setting Id {request.SettingId}: {result}";
				aeridyAndDeveloperLogger.Error(message);
				return Notification.ErrorFor(message);
			}
			judgment.SettingHistory.Add(judgmentEvent);

			return Notification.Empty;
        }

        protected override Notification<ResultType> Handle(Request request)
        {
            try
            {
                if (_repository.ExecuteScalar(new CountCasesWithIdScalarQuery(request.CaseId)) == 0)
                {
                    var notification = new Notification<ResultType>(Notification.WarningFor("Failed to find case in db with id " + request.CaseId))
                    {
                        Item = ResultType.ProcessAgain // try again later
                    };
                    return notification;
                }

                var result = Execute(request);
                if (!result.HasErrors)
                {
                    _unitOfWork.Commit();
                }
                return new Notification<ResultType>(result)
                {
                    Item = ResultType.Processed
                };
            }
            catch (GenericADOException exception)
            {
                _unitOfWork.Reinitialize();
                return new Notification<ResultType>(Notification.ErrorFor(exception.Message))
                {
                    Item = ResultType.ProcessAgain
                };
            }
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IHaveMessagePriority
        {
            public MessagePriority Priority => MessagePriority.UpdateJudgmentEventRecordAsync;
            public int CaseId { get; set; }
            public DateTime CreateDate { get; set; }
            public int CreatedById { get; set; }
            public string Details { get; set; }
            public string DocumentType { get; set; }
            public int SettingId { get; set; }
        }
    }
}