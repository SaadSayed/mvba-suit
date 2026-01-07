using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

    [UsedImplicitly]
    public sealed class GetJurisdictionById : RequestHandler<GetJurisdictionById.Request, Jurisdiction>
    {

        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetJurisdictionById(
	        IRepository repository)
        {
            _repository = repository;
        }
        [System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Jurisdiction>
        {
	        public Request(int jurisdictionId)
	        {
		        JurisdictionId = jurisdictionId;
	        }

	        public int JurisdictionId { get; }
        }

	    protected override Jurisdiction Handle(Request request)
        {
            return _repository
				.Get<Jurisdiction>(request.JurisdictionId);
        }
    }
}