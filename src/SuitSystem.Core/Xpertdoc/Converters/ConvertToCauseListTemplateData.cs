using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.Converters
{
    [UsedImplicitly]
    public sealed class ConvertToCauseListTemplateData : RequestHandler<ConvertToCauseListTemplateData.Request, Tuple<CauseListTemplateData, Notification>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToCauseListTemplateData(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Tuple<CauseListTemplateData, Notification> Convert(IEnumerable<Case> source, string causeListControlNumber, bool includeAccountNumbers, DocumentType documentType)
        {
            var converted = _mediator.Send(new ConvertToCourtModelForTemplatesList.Request(source, documentType)).Result;
            if (!converted.Item2.IsValid)
            {
                return new Tuple<CauseListTemplateData, Notification>(null, converted.Item2);
            }

            var causeListTemplateData = new CauseListTemplateData
            {
                ControlNumber = causeListControlNumber,
                IncludeAccountNumbers = includeAccountNumbers,
                Courts = converted.Item1
            };
            return new Tuple<CauseListTemplateData, Notification>(causeListTemplateData, Notification.Empty);
        }

        protected override Tuple<CauseListTemplateData, Notification> Handle(Request request)
        {
            return Convert(request.Source, request.CauseListControlNumber, request.IncludeAccountNumbers, request.DocumentType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<CauseListTemplateData, Notification>>
        {
            public Request([NotNull] IEnumerable<Case> source, [NotNull] string causeListControlNumber, bool includeAccountNumbers, DocumentType documentType)
            {
                Source = source;
                CauseListControlNumber = causeListControlNumber;
                IncludeAccountNumbers = includeAccountNumbers;
                DocumentType = documentType;
            }

            public IEnumerable<Case> Source { get; }
            public string CauseListControlNumber { get; }
            public bool IncludeAccountNumbers { get; }
            public DocumentType DocumentType { get; }
        }
    }
}