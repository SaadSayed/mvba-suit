using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class GetSubjurisdictionsInJurisdictionOrderedByContractSortName
        : RequestHandler<GetSubjurisdictionsInJurisdictionOrderedByContractSortName.Request, IOrderedEnumerable<Subjurisdiction>>
    {

        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSubjurisdictionsInJurisdictionOrderedByContractSortName(
	        IRepository repository)
        {
            _repository = repository;
        }
        [System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IOrderedEnumerable<Subjurisdiction>>
        {
	        public Request(int jurisdictionId)
	        {
		        JurisdictionId = jurisdictionId;
	        }

	        public Request(string jurisdictionKey)
	        {
		        JurisdictionKey = jurisdictionKey;
	        }

	        public string JurisdictionKey { get; }

	        public int JurisdictionId { get; }
        }

	    protected override IOrderedEnumerable<Subjurisdiction> Handle(Request request)
	    {
		    var subjurisdictionCache = nameof(SubjurisdictionCache).TryGetFromSessionStorage<SubjurisdictionCache>();
		    if (!(subjurisdictionCache is null) && subjurisdictionCache.HasAll)
		    {
			    var partialKey = Subjurisdiction.CreateKey(request.JurisdictionKey, "");
			    return subjurisdictionCache.ToList()
				    .Where(x => x.Key.StartsWith(partialKey)) // instead of .Jurisdiction.Key == message.JurisdictionKey which could cause Jurisdiction load 
				    .OrderBy(x => x.ContractSortName);
		    }

			if (!(request.JurisdictionKey is null))
            {
                return _repository.GetAll(new GetSubjurisdictionsByJurisdictionKeyQuery(request.JurisdictionKey))
                    .OrderBy(x => x.ContractSortName);
            }
            return _repository.GetAll(new GetSubjurisdictionsByJurisdictionIdQuery(request.JurisdictionId))
                .OrderBy(x => x.ContractSortName);
        }
    }
}