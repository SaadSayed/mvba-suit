using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Extensions;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateCitation : RequestHandler<PopulateCitation.Request, Alert>
    {

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.Citation);
        }

        private Alert Populate(IHavePopulateCitationFields source, Citation citation)
        {
            if (!source.IsValid<Citation>(out var alert))
            {
                return alert;
            }

            citation.CitationDate = source.CitationDate.TryGetDate();
            citation.IssueDate = source.IssueDate.TryGetDate();
            citation.Outcome = null;
            if (!(source.Outcome?.SelectedValue?.Key is null))
            {
                citation.Outcome = ServiceOutcomeType.GetFor(source.Outcome.SelectedValue.Key);
            }

            citation.OutcomeDate = source.OutcomeDate.TryGetDate();
            citation.ReturnDate = source.ReturnDate.TryGetDate();
            citation.Comments = source.Comments;
            citation.FirstPublicationDate = source.FirstPublicationDate.TryGetDate();
            citation.SecondPublicationDate = source.SecondPublicationDate.TryGetDate();

            return Alert.Empty();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateCitationFields source, Citation citation)
            {
                Source = source;
                Citation = citation;
            }

            public IHavePopulateCitationFields Source { get; }
            public Citation Citation { get; }
        }
    }
}