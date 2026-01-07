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
    public sealed class GenerateMultipleCommonServicePartyAddressLabelsInOneFileAngular : RequestHandler<GenerateMultipleCommonServicePartyAddressLabelsInOneFileAngular.Request, Alert>
    {
        private readonly IMediator _mediator;


        [System.Diagnostics.DebuggerStepThrough]
        public GenerateMultipleCommonServicePartyAddressLabelsInOneFileAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert GenerateMultipleAddressLabelsInOneFile(List<CommonServiceParty> commonServiceParties)
        {
            var addressLabels =
                commonServiceParties
                    .Where(x => x.ServiceAddress.CanPrintLabel())
                    .Select(x => _mediator.Send(new ConvertToAddressLabelAction.Request(x.ServiceAddress, x.ServiceParty)).Result)
                    .ToList();

            return _mediator.Send(new GenerateAddressLabel.Request(addressLabels)).Result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var commonServiceParties = new List<CommonServiceParty>();
            foreach (var id in request.ItemIds)
            {
                var commonServiceParty = _mediator.GetCommonServiceParty(id); // checked
                commonServiceParties.Add(commonServiceParty);
            }

            return GenerateMultipleAddressLabelsInOneFile(commonServiceParties);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(CommonServiceParty)), ValidationFieldLabel("Common Service Party")]
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}