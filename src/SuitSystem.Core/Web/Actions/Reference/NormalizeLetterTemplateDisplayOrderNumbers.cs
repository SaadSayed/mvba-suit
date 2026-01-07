using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class NormalizeLetterTemplateDisplayOrderNumbers : RequestHandler<NormalizeLetterTemplateDisplayOrderNumbers.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public NormalizeLetterTemplateDisplayOrderNumbers(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private Alert Normalize(IList<RavenLetterTemplate> templatesInOrder)
        {
            var displayOrderNumber = 1;
            foreach (var letterTemplate in templatesInOrder)
            {
                letterTemplate.DisplayOrderNumber = displayOrderNumber++;
            }

            foreach (var letterTemplate in templatesInOrder)
            {
                _ravenDbSaveService.Save(letterTemplate);
            }

            return Alert.Success("Letter Templates were successfully ordered.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var letterTemplates = _mediator
                .GetAllLetterTemplates()
                .ToList();
            var templatesInOrder = new List<RavenLetterTemplate>();
            foreach (var id in request.SortOrder)
            {
                if (id is null)
                {
                    return Alert.Failure("Unexpectedly received null LetterTemplate id in request.");
                }
                var value = "LetterTemplate/" + id.Split('/').Last();
                var letterTemplate = letterTemplates.SingleOrDefault(x => x.Id == value);
                if (letterTemplate is null)
                {
                    return Alert.Failure("Could not find LetterTemplate with id '"+id+"'");
                }
                templatesInOrder.Add(letterTemplate);
            }
            return Normalize(templatesInOrder);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationFieldLabel("Letter Template")]
            public IList<string> SortOrder { get; set; } = new List<string>();
        }
    }
}