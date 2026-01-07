using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class ListWorkingSetsAngular : RequestHandler<ListWorkingSetsAngular.Request, WorkingSetCasesModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListWorkingSetsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private WorkingSetCasesModel Show(List<Case> cases)
        {
            var result = new WorkingSetCasesModel();
            var myWorkingSets = _mediator.GetWorkingSetsForUserOrderedByDisplayOrderNumber().ToList();
            if (!myWorkingSets.Any())
            {
                return result;
            }

            var caseWithWorkingSetNames = new List<KeyValue>();
            foreach (var workingSet in myWorkingSets)
            {
                var workingSetContainer = workingSet.WorkingSetType.GetWorkingSetContainer(_mediator, workingSet.ReferenceId);
                if (!(workingSetContainer is null))
                {
                    caseWithWorkingSetNames.AddRange(workingSetContainer.GetOrderedCases().Select(x => new KeyValue(x.Id, workingSet.Name)));
                }
            }

            foreach (var @case in cases)
            {
                var workingSets = caseWithWorkingSetNames.Where(x => x.Id == @case.Id).Select(x => x.Value).Distinct().ToList();
                if (workingSets.Any())
                {
                    result.CaseWorkingSets.Add(new CaseWorkingSet
                    {
                        CaseId = @case.Id,
                        WorkingSets = workingSets
                    });
                }
            }

            return result;
        }

        protected override WorkingSetCasesModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new WorkingSetCasesModel
                {
                    Alert = alert
                };
            }

            var cases = new List<Case>();
            foreach (var id in request.CaseIds)
            {
                var @case = _mediator.GetSuitCase(id); // checked
                cases.Add(@case);
            }

            return Show(cases);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<WorkingSetCasesModel>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(Case)), ValidationFieldLabel("Case")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> CaseIds { get; set; } = new List<string>();
        }
    }
}