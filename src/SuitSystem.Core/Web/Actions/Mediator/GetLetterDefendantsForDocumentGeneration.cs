using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetLetterDefendantsForDocumentGeneration : RequestHandler<GetLetterDefendantsForDocumentGeneration.Request, List<LetterDefendantModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetLetterDefendantsForDocumentGeneration(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private List<LetterDefendantModel> Get(IEnumerable<Defendant> defendants)
        {
            return defendants
                .Select(GetLetterDefendantModel)
                .ToList();
        }

        private LetterDefendantModel GetLetterDefendantModel(Defendant x)
        {
            return new LetterDefendantModel
            {
                Id = x.Id,
                Name = x.Name,
                Answer = GenerateLetter.GetAnswerType(x.Answers),
                Capacity = x.Capacity.OrDefault().Description,
                MailingAddress = _mediator.Send(new GetDefendantMailingAddressWithFallbackToServiceAddress.Request(x)).Result?.FormatUsingCommaSeparator() ?? "",
                CauseNumber = x.Case.GetCaseNumber()
            };
        }

        protected override List<LetterDefendantModel> Handle(Request request)
        {
            return Get(request.Defendants);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<LetterDefendantModel>>
        {
            public Request(List<Defendant> defendants)
            {
                Defendants = defendants;
            }

            public List<Defendant> Defendants { get; }
        }
    }
}