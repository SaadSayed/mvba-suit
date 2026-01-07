using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class AddCasesToWorkingSetAngular : RequestHandler<AddCasesToWorkingSetAngular.Request, WorkingSetCasesModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public AddCasesToWorkingSetAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private WorkingSetCasesModel Add(WorkingSet workingSet, IReadOnlyCollection<Case> cases)
        {
            var result = new WorkingSetCasesModel();
            var alert = _mediator.Send(new SetWorkingSetAsActive.Request(workingSet)).Result;
            if (!alert.IsSuccess())
            {
                result.Alert = alert;
                return result;
            }

            alert = Alert.Empty();
            foreach (var @case in cases)
            {
                var r = workingSet.WorkingSetType.AddToWorkingSet(_mediator, workingSet, @case);
                if (!r.IsSuccess())
                {
                    result.ErrorCaseIds.Add(@case.Id);
                    alert = Alert.Failure($"Case {@case.GetCaseNumber()} cannot be added to the active working set - {r.Text}");
                }
            }

            if (alert.IsSuccess())
            {
                result.Alert = Alert.Success(cases.Count + cases.ChooseSingularOrPlural(" case has", " cases have") + $" been successfully added to Working Set: {workingSet.Name}");
            }
            else
            {
                var message = alert.Text;
                result.Alert = string.IsNullOrEmpty(message) ? Alert.Failure($"Some or all cases couldn't be added to Working Set: {workingSet.Name}") : Alert.Failure(message);
            }

            var user = _mediator.CurrentUser();
            result.WorkingSetList = _mediator.Send(new GetWorkingSetsForUserAngular.Request(user)).Result;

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

            var workingSet = _mediator.GetWorkingSet(request.WorkingSetId); // checked

            var cases = new List<Case>();
            foreach (var id in request.CaseIds)
            {
                var @case = _mediator.GetSuitCase(id); // checked
                cases.Add(@case);
            }

            return Add(workingSet, cases);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<WorkingSetCasesModel>
        {
            [TsNotNull, NotNull, ValidationType(typeof(WorkingSet))]
            public string WorkingSetId { get; set; } = "";
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(Case)), ValidationFieldLabel("Case")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> CaseIds { get; set; } = new List<string>();
        }
    }
}