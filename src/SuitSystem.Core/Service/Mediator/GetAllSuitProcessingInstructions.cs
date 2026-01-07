using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetAllSuitProcessingInstructions : RequestHandler<GetAllSuitProcessingInstructions.Request, List<SuitProcessingInstruction>>
	{
		private readonly IMediator _mediator;
		
		[System.Diagnostics.DebuggerStepThrough]
		public GetAllSuitProcessingInstructions(
			IMediator mediator)
		{
			_mediator = mediator;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<List<SuitProcessingInstruction>>
		{
		}

		protected override List<SuitProcessingInstruction> Handle(Request request)
		{
			return GetOffices().ToList();
		}

		private IEnumerable<SuitProcessingInstruction> GetOffices()
		{
			return _mediator
				.GetAllJurisdictions()
				.Select(x=>_mediator.TryGetSuitProcessingInstruction(x.Key))
				.Where(x=>!(x is null));
		}
	}
}