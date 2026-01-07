using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class NormalizeCaseDisplayOrderNumbersAngular : RequestHandler<NormalizeCaseDisplayOrderNumbersAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public NormalizeCaseDisplayOrderNumbersAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Normalize(WorkingSet workingSet, ICollection<string> requestSortOrder)
        {
            var workingSetContainer = workingSet.WorkingSetType.GetWorkingSetContainer(_mediator, workingSet.ReferenceId);

            if (workingSetContainer is null)
            {
                return Alert.Failure("Cannot reorder cases when the working set doesn't exist.");
            }

            if (workingSet.WorkingSetType == WorkingSetType.Setting)
            {
                var activeCases = ((Setting)workingSetContainer).Cases.Count(x => !x.Withdrawn);
                if (activeCases != requestSortOrder.Count)
                {
                    return Alert.Failure("One or more cases have been added or removed from the Setting. Please refresh the page before you change the order of cases.");
                }
            }
            else if (workingSetContainer.GetOrderedCases().Count() != requestSortOrder.Count)
            {
                return Alert.Failure("One or more cases have been added or removed from the working set. Please refresh the page before you change the order of cases.");
            }

            {
                var ids = new List<int>();
                foreach (var id in requestSortOrder)
                {
                    if (workingSet.WorkingSetType == WorkingSetType.Normal)
                    {
                        var (@case, caseAlert) = _mediator.TryGetCaseOrAlert(id); // not checked
                        if (@case is null)
                        {
                            return caseAlert;
                        }
                        ids.Add(@case.Id);
                        continue;
                    }

                    if (workingSet.WorkingSetType == WorkingSetType.Setting)
                    {
                        var (settingCase, settingCaseAlert) = _mediator.TryGetSettingCaseOrAlert(id); // not checked
                        if (settingCase is null)
                        {
                            return settingCaseAlert;
                        }
                        ids.Add(settingCase.Id);
                        continue;
                    }

                    if (workingSet.WorkingSetType == WorkingSetType.Sale)
                    {
                        var (@case, caseAlert) = _mediator.TryGetCaseOrAlert(id); // not checked
                        if (@case is null)
                        {
                            return caseAlert;
                        }
                        ids.Add(@case.Id);
                        continue;
                    }
                    return Alert.Failure("Don't know how to verify ids for WorkingSet type "+workingSet.WorkingSetType.Key);
                }
                _mediator.Send(new UpdateWorkingSetDisplayOrderNumbers.Request(workingSet.WorkingSetType, workingSetContainer, ids)).Wait();
            }

            var notification = workingSet.WorkingSetType.SaveWorkingSetContainer(_mediator, workingSetContainer);
            return notification.ToAlert("Successfully ordered the cases in the working set.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var workingSet = _mediator.GetWorkingSet(request.Id); // checked

            return Normalize(workingSet, request.SortOrder);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(WorkingSet))]
            public string Id { get; set; } = "";
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationFieldLabel("Case")]
            public IList<string> SortOrder { get; set; } = new List<string>();
        }
    }
}