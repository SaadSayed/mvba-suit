using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GenerateMultipleUSAttorneyAddressLabelsInOneFileAngular : RequestHandler<GenerateMultipleUSAttorneyAddressLabelsInOneFileAngular.Request, Alert>
    {
        private readonly IMediator _mediator;


        [System.Diagnostics.DebuggerStepThrough]
        public GenerateMultipleUSAttorneyAddressLabelsInOneFileAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate(IEnumerable<USAttorney> federalAttorneys)
        {
            var addressLabels = federalAttorneys
                    .Where(x => x.Address.CanPrintLabel())
                    .Select(x => _mediator.Send(new ConvertToAddressLabelAction.Request(x.Address, "U.S. Attorney")).Result)
                    .ToList();

            return _mediator.Send(new GenerateAddressLabel.Request(addressLabels)).Result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var federalAttorneys = new List<USAttorney>();
            foreach (var id in request.ItemIds)
            {
                var federalAttorney = _mediator.GetUsAttorney(id); // checked
                federalAttorneys.Add(federalAttorney);
            }

            return Generate(federalAttorneys);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(USAttorney)), ValidationFieldLabel("US Attorney")]
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}