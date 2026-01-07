using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToUsAttorneyReactModel : RequestHandler<ConvertToUsAttorneyReactModel.Request, USAttorneyReactModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToUsAttorneyReactModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private USAttorneyReactModel Convert(USAttorney source)
        {
            var usAttorneyModel = new USAttorneyReactModel
            {
                CourtDistrict = new KeyAndDescriptionReactModel(source.District, source.District),
                Address = _mediator.Send(new ConvertToReactUsAddressModelWithCounty.Request(source.Address)).Result,
                Id = source.Id.ToString(),
                CourtDivision = source.Division,
                CanDownloadLabel = source.Address.CanPrintLabel()
            };

            return usAttorneyModel;
        }
        
        protected override USAttorneyReactModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<USAttorneyReactModel>
        {
            public Request([CanBeNull] USAttorney source)
            {
                Source = source;
            }

            [CanBeNull]
            public USAttorney Source { get; }
        }
    }
}