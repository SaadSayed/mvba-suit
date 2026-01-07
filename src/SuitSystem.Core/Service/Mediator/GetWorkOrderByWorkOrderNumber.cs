using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetWorkOrderByWorkOrderNumber : RequestHandler<GetWorkOrderByWorkOrderNumber.Request, RavenWorkOrder>
	{

		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetWorkOrderByWorkOrderNumber(
			IRavenDbRepository ravenDbRepository)
		{
			_ravenDbRepository = ravenDbRepository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<RavenWorkOrder>
		{
			public Request(string workOrderNumber)
			{
				WorkOrderNumber = workOrderNumber;
			}

			public string WorkOrderNumber { get; }
		}

		protected override RavenWorkOrder Handle(Request request)
		{
			return LoadWorkOrder(request.WorkOrderNumber);
		}

		private RavenWorkOrder LoadWorkOrder(string workOrderNumber)
		{
			var workOrder = _ravenDbRepository.Get<RavenWorkOrder>(workOrderNumber);
			return workOrder;
		}
	}
}