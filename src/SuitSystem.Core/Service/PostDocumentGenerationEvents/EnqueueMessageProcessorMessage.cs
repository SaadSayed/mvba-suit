using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Service.PostDocumentGenerationEvents
{

	[UsedImplicitly]
	public sealed class EnqueueMessageProcessorMessage : RequestHandler<EnqueueMessageProcessorMessage.Request,Tuple<string, DataloadLogEntry[]>>
	{

		private readonly IRavenDbMessageRepository _ravenDbMessageRepository;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public EnqueueMessageProcessorMessage(
			IRavenDbMessageRepository ravenDbMessageRepository,
			IMediator mediator)
		{
			_ravenDbMessageRepository = ravenDbMessageRepository;
			_mediator = mediator;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Tuple<string, DataloadLogEntry[]>>
		{
			public Request(IHaveMessagePriority request)
			{
                RequestWithPriority = request;
			}

			public IHaveMessagePriority RequestWithPriority { get; set; }
		}

		protected override Tuple<string, DataloadLogEntry[]> Handle(Request request)
		{
			return _ravenDbMessageRepository.Save(request.RequestWithPriority, _mediator.CurrentUser().LoginName);
		}
	}
}