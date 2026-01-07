using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListLetterTemplates : RequestHandler<ListLetterTemplates.Request, ReactResponseListModel<MailoutLetterTemplateListItem>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListLetterTemplates(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private static IEnumerable<MailoutLetterTemplateListItem> GetLetterTemplates(IEnumerable<RavenLetterTemplate> letterTemplates)
        {
            return letterTemplates
                .Select(GetLetterTemplateListItemModel)
                .ToList();
        }

        private static MailoutLetterTemplateListItem GetLetterTemplateListItemModel(RavenLetterTemplate x)
        {
            return new MailoutLetterTemplateListItem
            {
                Id = x.ControlNumber,
                Name = x.Name,
                DisplayOrderNumber = x.DisplayOrderNumber,
                IsActive = x.Active
            };
        }

        protected override ReactResponseListModel<MailoutLetterTemplateListItem> Handle(Request request)
        {
            var letterTemplates = GetLetterTemplates(_mediator.GetAllLetterTemplates()).ToList();
            return new ReactResponseListModel<MailoutLetterTemplateListItem>(letterTemplates, Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<MailoutLetterTemplateListItem>>
        {
        }
    }
}