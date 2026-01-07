using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetWaiverOfServiceDefendantsForDocumentGeneration : RequestHandler<GetWaiverOfServiceDefendantsForDocumentGeneration.Request, List<LetterDefendantModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetWaiverOfServiceDefendantsForDocumentGeneration(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private List<LetterDefendantModel> Get(IReadOnlyCollection<Case> orderedCases)
        {
            var defendants = orderedCases.SelectMany(x => x.ActiveDefendants).ToList();
            var caseAttorneys = _mediator.Send(new GetCaseAttorneys.Request(orderedCases)).Result.ToList();
            return defendants.Except(caseAttorneys.SelectMany(attorney => attorney.Defendants))
                .Where(x => x.DefendantType == SuitDefendantType.Individual || !string.IsNullOrEmpty(x.ServiceParty))
                .Select(GetLetterDefendantModel)
                .ToList();
        }

        private LetterDefendantModel GetLetterDefendantModel(Defendant x)
        {
            return new LetterDefendantModel
            {
                Id = x.Id,
                Name = x.Name,
                Capacity = x.Capacity.OrDefault().Description,
                MailingAddress = _mediator.Send(new GetDefendantMailingAddressWithFallbackToServiceAddress.Request(x)).Result?.FormatUsingCommaSeparator() ?? "",
                CauseNumber = x.Case.GetCaseNumber()
            };
        }

        protected override List<LetterDefendantModel> Handle(Request request)
        {
            return Get(request.OrderedCases);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<LetterDefendantModel>>
        {
            public Request(List<Case> orderedCases)
            {
                OrderedCases = orderedCases;
            }

            public List<Case> OrderedCases { get; }
        }
    }
}