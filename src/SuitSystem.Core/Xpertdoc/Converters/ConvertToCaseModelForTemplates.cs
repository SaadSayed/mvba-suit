using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Converters
{
    [UsedImplicitly]
    public sealed class ConvertToCaseModelForTemplates : RequestHandler<ConvertToCaseModelForTemplates.Request, Tuple<CaseModelForTemplates, Notification>>
    {
        public static Tuple<CaseModelForTemplates, Notification> Convert(Case source, DocumentType documentType)
        {
            var @case = source.MapTo<CaseModelForTemplates>();
            var caseTitleResearchFees = source.GetTitleResearchFees();
            if (!caseTitleResearchFees.Item2.IsValid)
            {
                return new Tuple<CaseModelForTemplates, Notification>(null, caseTitleResearchFees.Item2);
            }

            @case.TitleResearchFees = caseTitleResearchFees.Item1;
            if (documentType == DocumentType.CauseList || documentType == DocumentType.SetList)
            {
                @case.AccountNumbers = source.ActiveTracts
                    .OrderBy(x => x.DisplayOrderNumber)
                    .Select(x => x.AccountNumber)
                    .Distinct()
                    .InSetsOf(3)
                    .ToList();
            }
            else
            {
                @case.AccountNumbers = source.ActiveTracts
                    .OrderBy(x => x.DisplayOrderNumber)
                    .SelectMany(x => x.TractPropertyAccounts)
                    .Select(x => x.AccountNumber)
                    .Distinct()
                    .InSetsOf(3)
                    .ToList();
            }

            if (@case.AccountNumbers?.Any() == true)
            {
                var lastRow = @case.AccountNumbers.Last();
                while (lastRow.Count < 3)
                {
                    lastRow.Add("");
                }
            }

            return new Tuple<CaseModelForTemplates, Notification>(@case, Notification.Empty);
        }

        protected override Tuple<CaseModelForTemplates, Notification> Handle(Request request)
        {
            return Convert(request.Source, request.DocumentType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<CaseModelForTemplates, Notification>>
        {
            public Request([NotNull] Case source, DocumentType documentType)
            {
                Source = source;
                DocumentType = documentType;
            }

            public Case Source { get; }
            public DocumentType DocumentType { get; }
        }
    }
}