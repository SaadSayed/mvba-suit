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
    public sealed class GenerateMultipleLawOfficerAddressLabelsInOneFileAngular : RequestHandler<GenerateMultipleLawOfficerAddressLabelsInOneFileAngular.Request, Alert>
    {
        private readonly IMediator _mediator;


        [System.Diagnostics.DebuggerStepThrough]
        public GenerateMultipleLawOfficerAddressLabelsInOneFileAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate(IList<LawOfficer> lawOfficers)
        {
            var addressLabels =
                lawOfficers
                    .Where(x => x.Address.CanPrintLabel())
                    .Select(x => _mediator.Send(new ConvertToAddressLabelAction.Request(x.Address ?? new Address(), x.LawOfficerType.Description + " " + x.Name)).Result)
                    .ToList();

            return _mediator.Send(new GenerateAddressLabel.Request(addressLabels)).Result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var lawOfficers = new List<LawOfficer>();
            foreach (var id in request.ItemIds)
            {
                var lawOfficer = _mediator.GetLawOfficer(id); // checked
                lawOfficers.Add(lawOfficer);
            }
            return Generate(lawOfficers);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(LawOfficer)), ValidationFieldLabel("Law Officer")]
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}