using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using NHibernate.Exceptions;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Service.eFileTexas.Model;
using SuitSystem.Core.Service.LastActions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions;

namespace SuitSystem.Core.Service.eFileTexas.MessageHandlers
{
    [UsedImplicitly]
    public sealed class SubmitEFileTexasCaseFilingAsync : RequestHandler<SubmitEFileTexasCaseFilingAsync.Request, Notification<ResultType>>
    {
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;

        [System.Diagnostics.DebuggerStepThrough]
        public SubmitEFileTexasCaseFilingAsync(
            IUnitOfWork unitOfWork,
            IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _mediator = mediator;
        }

        protected override Notification<ResultType> Handle(Request request)
        {
            if (!_mediator.Send(new GetSystemSettings.Request()).Result.EFilingIsEnabled)
            {
                return new Notification<ResultType>
                {
                    Item = ResultType.DelayProcessing
                };
            }

            try
            {
                var submitFiling = _mediator.Send(new SubmitEFileTexasFiling.Request(request.Case, request.CreatedBy)).Result;
                var notification = new Notification<ResultType>
                {
                    Item = submitFiling ? ResultType.Processed : ResultType.ProcessAgain
                };
                if (!submitFiling)
                {
                    notification.Add(Notification.WarningFor("Failed to submit filing."));
                }

                return notification;
            }
            catch (GenericADOException exception)
            {
                _unitOfWork.Reinitialize();
                var notification = new Notification<ResultType>(Notification.ErrorFor(exception.Message))
                {
                    Item = ResultType.ProcessAgain
                };
                return notification;
            }
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IHaveMessagePriority
        {
            public Request(EFileTexasCase @case, string createdBy)
            {
                Case = @case;
                CreatedBy = createdBy;
            }

            public EFileTexasCase Case { get; }
            public string CreatedBy { get; }
            public MessagePriority Priority => MessagePriority.SubmitEFileTexasCaseFilingAsync;
        }
    }
}