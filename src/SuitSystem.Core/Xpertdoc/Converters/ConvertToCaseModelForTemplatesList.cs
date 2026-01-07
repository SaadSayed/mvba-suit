using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Converters
{
    [UsedImplicitly]
    public sealed class ConvertToCaseModelForTemplatesList : RequestHandler<ConvertToCaseModelForTemplatesList.Request, Tuple<IList<CaseModelForTemplates>, Notification>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToCaseModelForTemplatesList(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Tuple<IList<CaseModelForTemplates>, Notification> Convert([NotNull, ItemNotNull] IEnumerable<Case> source, DocumentType documentType)
        {
            var list = new List<CaseModelForTemplates>();
            foreach (var s in source)
            {
                var converted = _mediator.Send(new ConvertToCaseModelForTemplates.Request(s, documentType)).Result;
                if (!converted.Item2.IsValid)
                {
                    return new Tuple<IList<CaseModelForTemplates>, Notification>(null, converted.Item2);
                }

                list.Add(converted.Item1);
            }

            return new Tuple<IList<CaseModelForTemplates>, Notification>(list, Notification.Empty);
        }

        protected override Tuple<IList<CaseModelForTemplates>, Notification> Handle(Request request)
        {
            return Convert(request.Source, request.DocumentType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<IList<CaseModelForTemplates>, Notification>>
        {
            public Request([NotNull, ItemNotNull] IEnumerable<Case> source, DocumentType documentType)
            {
                Source = source;
                DocumentType = documentType;
            }

            public IEnumerable<Case> Source { get; }
            public DocumentType DocumentType { get; }
        }
    }
}