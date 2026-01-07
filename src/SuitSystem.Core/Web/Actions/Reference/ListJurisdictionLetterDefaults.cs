using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListJurisdictionLetterDefaults : RequestHandler<ListJurisdictionLetterDefaults.Request, ReactResponseListModel<JurisdictionLetterDefaultListItem>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public ListJurisdictionLetterDefaults(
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
            IList<RavenJurisdictionLetterDefault> defaults;
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = session.Query<RavenJurisdictionLetterDefault>();
                defaults = session.GetAllFrom(query).ToList();
            }

            var items = defaults
                .Select(GetModel)
                .OrderBy(x => x.JurisdictionDefaultId)
                .ThenBy(x => _mediator.TryGetLetterTemplate(x.LetterTemplateId)?.DisplayOrderNumber ?? 0)
                .ToList();
            return new ReactResponseListModel<JurisdictionLetterDefaultListItem>(items, Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<JurisdictionLetterDefaultListItem>>
        {
        }
    }
}