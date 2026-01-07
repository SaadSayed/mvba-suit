using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Model;

using Case = SuitSystem.Core.Domain.Case;

namespace SuitSystem.Core.Xpertdoc.Converters
{
    [UsedImplicitly]
    public sealed class ConvertToCourtModelForTemplatesList : RequestHandler<ConvertToCourtModelForTemplatesList.Request, Tuple<List<CourtModelForTemplates>, Notification>>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public ConvertToCourtModelForTemplatesList(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Tuple<List<CourtModelForTemplates>, Notification> Convert(IEnumerable<Case> source, DocumentType documentType)
        {
            var courts = GroupCasesByCountyAndCourtType(source, documentType);
            if (!courts.Item2.IsValid)
            {
                return courts;
            }

            if (courts.Item1.Any())
            {
                courts.Item1.Last().AddPageBreak = false;
            }

            return courts;
        }

        private Tuple<List<CourtModelForTemplates>, Notification> GroupCasesByCountyAndCourtType(IEnumerable<Case> cases, DocumentType documentType)
        {
            var list = new List<CourtModelForTemplates>();
            var casesByFilingCounty = cases
                .GroupBy(x => x.FilingCounty);
            foreach (var countyGroup in casesByFilingCounty)
            {
                var casesByCourtType = countyGroup.GroupBy(x => x.FilingCourt is null ? CourtType.District : x.FilingCourt.CourtType);
                foreach (var courtTypeGroup in casesByCourtType)
                {
                    var cases1 = _mediator.Send(new ConvertToCaseModelForTemplatesList.Request(courtTypeGroup, documentType)).Result;
                    if (!cases1.Item2.IsValid)
                    {
                        return new Tuple<List<CourtModelForTemplates>, Notification>(null, cases1.Item2);
                    }

                    list.Add(new CourtModelForTemplates
                    {
                        CaseCountyName = countyGroup.Key?.Name ?? "_____",
                        Cases = cases1.Item1,
                        CourtDescription = courtTypeGroup.Key.Description
                    });
                }
            }

            return new Tuple<List<CourtModelForTemplates>, Notification>(list, Notification.Empty);
        }

        protected override Tuple<List<CourtModelForTemplates>, Notification> Handle(Request request)
        {
            return Convert(request.Source, request.DocumentType);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<List<CourtModelForTemplates>, Notification>>
        {
            public Request(IEnumerable<Case> source, DocumentType documentType)
            {
                Source = source;
                DocumentType = documentType;
            }

            public IEnumerable<Case> Source { get; }
            public DocumentType DocumentType { get; }
        }
    }
}