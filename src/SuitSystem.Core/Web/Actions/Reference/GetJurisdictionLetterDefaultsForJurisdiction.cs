using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetJurisdictionLetterDefaultsForJurisdiction : RequestHandler<GetJurisdictionLetterDefaultsForJurisdiction.Request, ReactResponseListModel<JurisdictionLetterDefaultListItem>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetJurisdictionLetterDefaultsForJurisdiction(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private JurisdictionLetterDefaultListItem GetModel(RavenJurisdictionLetterDefault @default)
        {
            var defaultLetterTemplateId = @default.LetterTemplateId;
            var letterTemplate = _mediator.TryGetLetterTemplate(@default.LetterTemplateId);
            return new JurisdictionLetterDefaultListItem
            {
                Id = @default.Id.Split('/').Last(),
                JurisdictionDefaultId = @default.JurisdictionKey,
                LetterTemplateId = defaultLetterTemplateId,
                LetterTemplateName = letterTemplate?.Name ?? "(missing letter template with id '" + @default.LetterTemplateId + "')"
            };
        }

        protected override ReactResponseListModel<JurisdictionLetterDefaultListItem> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseListModel<JurisdictionLetterDefaultListItem>(null, alert);
            }

            IList<RavenJurisdictionLetterDefault> defaults;
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = session.Query<RavenJurisdictionLetterDefault>();
                var filtered = query.Where(x=>x.JurisdictionKey == request.JurisdictionKey);
                defaults = session.GetAllFrom(filtered).ToList();
            }

            var items = defaults
                .Select(GetModel)
                .OrderBy(x => _mediator.TryGetLetterTemplate(x.LetterTemplateId)?.DisplayOrderNumber ?? 0)
                .ThenBy(x=>x.LetterTemplateName)
                .ToList();
            return new ReactResponseListModel<JurisdictionLetterDefaultListItem>(items, Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<JurisdictionLetterDefaultListItem>>
        {
            public Request(string jurisdictionKey)
            {
                JurisdictionKey = jurisdictionKey;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
            public string JurisdictionKey { get; }
        }
    }
}