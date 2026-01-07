using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class ShowCaseSetUpdateTaxes : RequestHandler<ShowCaseSetUpdateTaxes.Request, WorkingSetUpdateTaxModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ShowCaseSetUpdateTaxes(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private WorkingSetUpdateTaxModel Edit(WorkingSet workingSet)
        {
            var caseSet = workingSet.WorkingSetType.GetWorkingSetContainer(_mediator, workingSet.ReferenceId);

            var model = new WorkingSetUpdateTaxModel
            {
                Id = workingSet.ReferenceId,
                Name = workingSet.Name,
                WorkingSetId = workingSet.Id
            };

            if (!(caseSet is null))
            {
                var cases = caseSet.GetOrderedCases().Where(x => !x.Inactive).ToList();
                model.CaseCount = cases.Count;

                foreach (var @case in cases)
                {
                    model.Cases.Add(_mediator.Send(new GetSuitCaseCurrentTaxes.Request(@case)).Result);
                }

                model.CanUpdateTaxes = model.Cases.Any(x => x.CanUpdateTaxes);
                model.CaseCount = model.Cases.Count;
            }

            return model;
        }

        protected override WorkingSetUpdateTaxModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new WorkingSetUpdateTaxModel
                {
                    Alert = alert
                };
            }

            var workingSet = _mediator.GetWorkingSet(request.WorkingSetId); // checked

            return Edit(workingSet);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<WorkingSetUpdateTaxModel>
        {
            public Request(string workingSetId)
            {
                WorkingSetId = workingSetId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(WorkingSet))]
            public string WorkingSetId { get; }
        }
    }
}