using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ChangeLetterTemplateIsActive : RequestHandler<ChangeLetterTemplateIsActive.Request, Alert>
    {
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IRavenDbSaveService _ravenDbSaveService;
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public ChangeLetterTemplateIsActive(
            IRavenDbRepository ravenDbRepository,
            IRavenDbSaveService ravenDbSaveService,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _ravenDbSaveService = ravenDbSaveService;
            _mediator = mediator;
        }

        private Alert Update(RavenLetterTemplate letterTemplate, bool requestIsActive)
        {
            var activeBefore = letterTemplate.Active;
            letterTemplate.Active = requestIsActive;
            if (activeBefore != letterTemplate.Active)
            {
                letterTemplate.DisplayOrderNumber = _mediator.Send(new GetAllLetterTemplates.Request()).Result.Count + 1;
                    // When an active letter template is set to inactive
                    //
                    //     set the newly inactive letter template's priority number to be last in the list
                    //     then normalize

                    // When an inactive template is set to active
                    //
                    //     Change the letter templates priority number to be last in the active list
                    //     then normalize
            }

            _ravenDbSaveService.Save(letterTemplate);

            if (activeBefore != letterTemplate.Active)
            {
                NormalizeDisplayOrderNumbers();
            }

            return Alert.Success("Letter template was "+(requestIsActive ? "reactivated" : "deactivated") +".");
        }

        private void NormalizeDisplayOrderNumbers()
        {
            // the new template should have a DisplayOrderNumber greater than existing active LetterTemplates
            // and less than the lowest DisplayOrderNumber of inactive LetterTemplates
            var ravenLetterTemplates = _mediator
                .GetAllLetterTemplates()
                .ToList();
            var letterTemplateIds = ravenLetterTemplates
                .OrderBy(x => x.Active ? 0 : 1)
                .ThenBy(x => x.DisplayOrderNumber)
                .Select(x => x.Id)
                .ToList();

            _mediator.Send(new NormalizeLetterTemplateDisplayOrderNumbers.Request
            {
                SortOrder = letterTemplateIds
            }).Wait();
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var letterTemplate = _ravenDbRepository.Get<RavenLetterTemplate>(request.Id);
            if (letterTemplate is null)
            {
                return Alert.Failure("Cannot find letter template with id '" + request.Id+"'");
            }
            return Update(letterTemplate, request.IsActive);
        }

        [ExportTsInterface, TsIgnoreBase]
        [DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string Id { get; set; } = "";
            public bool IsActive { get; set; }
        }
    }
}