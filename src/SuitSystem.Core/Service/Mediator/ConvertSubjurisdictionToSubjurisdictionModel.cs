using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Service.Mediator
{

    [UsedImplicitly]
    public sealed class ConvertSubjurisdictionToSubjurisdictionModel : RequestHandler<ConvertSubjurisdictionToSubjurisdictionModel.Request, SubjurisdictionModel>
    {
	    [System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<SubjurisdictionModel>
	    {
		    public Request(Subjurisdiction subjurisdiction)
		    {
			    Subjurisdiction = subjurisdiction;
		    }

		    public Subjurisdiction Subjurisdiction { get; }
	    }

	    protected override SubjurisdictionModel Handle(Request request)
        {
            var subjurisdiction = request.Subjurisdiction;
            var model = new SubjurisdictionModel
            {
                Active = subjurisdiction.Active,
                ContractSortName = subjurisdiction.ContractSortName,
                DisplayOrderNumber = subjurisdiction.DisplayOrderNumber,
                Id = subjurisdiction.Id,
                IsSelectForProcessing = subjurisdiction.IsSelectForProcessing,
                Key = subjurisdiction.Key,
                SubjurisdictionCode = subjurisdiction.SubjurisdictionCode
            };
            return model;
        }
    }
}