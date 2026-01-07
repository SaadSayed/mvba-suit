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
    public sealed class GenerateMultipleCommonDefendantAddressLabelsInOneFileAngular : RequestHandler<GenerateMultipleCommonDefendantAddressLabelsInOneFileAngular.Request, Alert>
    {
        private readonly IMediator _mediator;


        [System.Diagnostics.DebuggerStepThrough]
        public GenerateMultipleCommonDefendantAddressLabelsInOneFileAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert GenerateMultipleLabelsInOneFile(List<CommonDefendant> commonDefendants)
        {
            var addressLabels =
                commonDefendants
                    .Where(x => (x.MailingAddress ?? x.ServiceAddress).CanPrintLabel())
                    .Select(x => _mediator.Send(new ConvertToAddressLabelAction.Request(x.MailingAddress ?? x.ServiceAddress ?? new Address(), x.Name, GetCompany(x))).Result)
                    .ToList();

            return _mediator.Send(new GenerateAddressLabel.Request(addressLabels)).Result;
        }

        [CanBeNull]
        private static string GetCompany(CommonDefendant x)
        {
            if (!(x.Information is null))
            {
                return x.Information;
            }

            if (x.MailingAddress is null && !(x.ServiceParty is null))
            {
                return x.ServiceParty + " - " + x.ServicePartyType.Description;
            }

            return null;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var commonDefendants = new List<CommonDefendant>();
            foreach (var id in request.ItemIds)
            {
                var commonDefendant = _mediator.GetCommonDefendant(id); // checked
                commonDefendants.Add(commonDefendant);
            }

            return GenerateMultipleLabelsInOneFile(commonDefendants);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(CommonDefendant)), ValidationFieldLabel("Common Defendant")]
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}