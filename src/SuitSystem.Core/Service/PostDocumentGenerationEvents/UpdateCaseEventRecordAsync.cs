using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using NHibernate.Exceptions;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Converters;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Mediator;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Service.LastActions;
using SuitSystem.Core.Service.Mediator;

using DocumentType = SuitSystem.Core.Domain.NamedConstants.DocumentType;

namespace SuitSystem.Core.Service.PostDocumentGenerationEvents
{

	[UsedImplicitly]
	public sealed class UpdateCaseEventRecordAsync : RequestHandler<UpdateCaseEventRecordAsync.Request, Notification<ResultType>>
    {
        private readonly IRepository _repository;
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public UpdateCaseEventRecordAsync(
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
			var createdBy = _mediator.TryGetUserAndResolveAlias(request.CreatedByLoginName);
            if (createdBy is null)
            {
                return Notification.ErrorFor("Failed to record case event because user ("+ request.CreatedByLoginName+") was not found in the db.");
            }
			var documentType = DocumentType.GetFor(request.DocumentType);
			foreach (var caseEventType in request.CaseEventTypes.Select(SuitCaseEventType.GetFor))
			{
// ReSharper disable once AssignNullToNotNullAttribute
				var caseEvent = _mediator.Send(new ConvertToSuitCaseCaseEvent.Request(createdBy, request.CreateDate, request.CreateDate, @case, caseEventType, documentType, request.Details, request.ReferenceId)).Result;
                _mediator.Send(new AddEventToCaseHistory.Request(@case, caseEvent)).Wait();
			}

			var result = _mediator.SaveToSqlServer(@case);
			if (!result.IsSuccess())
			{
				return Notification.ErrorFor($"Failed to record case event by {request.CreatedByLoginName} for case {request.CaseId}");
			}

			return Notification.Empty;
		}

		public static bool IsDuplicate(SuitCaseEventType caseEventType, DocumentType documentType, int? referenceId, DateTime createDate, string details, IEnumerable<CaseEvent> events)
        {
            var matches = events.Where(x => x.Event == caseEventType).ToList();
			var matches1 = matches.Where(x => x.Document == documentType).ToList();
			var matches2 = matches1.Where(x => x.ReferenceId == referenceId).ToList();
            var matches3 = matches2.Where(x => x.Details == details).ToList();
            var totalSeconds = matches3.Select(x => (createDate - x.CreateDate).TotalSeconds).ToList();

            return totalSeconds.Any(x=>x < 1);
        }

        protected override Notification<ResultType> Handle(Request request)
        {
            try
            {
                if (_repository.ExecuteScalar(new CountCasesWithIdScalarQuery(request.CaseId)) == 0)
                {
                    return new Notification<ResultType>(Notification.ErrorFor("Case doesn't exist in the system"))
                    {
                        Item = ResultType.Processed // case doesn't exist
                    };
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
                    Item = ResultType.Processed
                };
            }
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IHaveMessagePriority
        {
            public MessagePriority Priority => MessagePriority.UpdateCaseEventRecordAsync;

            public string[] CaseEventTypes { get; set; }
            public int CaseId { get; set; }
            /// <summary>
            /// This property exists so we can tell whether the case has a control number from the log files BUGZ 100877
            /// </summary>
            public string CauseNumber { get; set; }
            public DateTime CreateDate { get; set; }
            public string CreatedByLoginName { get; set; }
            public string Details { get; set; }
            public string DocumentType { get; set; }
            public int? ReferenceId { get; set; }
        }
    }
}