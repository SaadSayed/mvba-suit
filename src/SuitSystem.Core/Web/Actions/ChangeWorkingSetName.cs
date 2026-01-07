using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class ChangeWorkingSetName : RequestHandler<ChangeWorkingSetName.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ChangeWorkingSetName(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Update(WorkingSet workingSet, string requestName)
        {
            var workingSetListModel = _mediator.Send(new GetWorkingSetsForUserAngular.Request()).Result;
            if (workingSetListModel.Items.Where(x => x.Id != workingSet.Id).Any(x => string.Equals(x.Name.Trim(), requestName.Trim(), StringComparison.CurrentCultureIgnoreCase)))
            {
                return Alert.Failure("You already have a working set with this name.");
            }
            var workingSetsWithSameReferenceId = _mediator.GetWorkingSetsByReferenceId(workingSet.ReferenceId).ToList();
            var otherOwners = workingSetsWithSameReferenceId.Where(x => x.Owner != workingSet.Owner).Select(x => x.Owner).ToList();
            if (otherOwners.Any())
            {
                foreach (var owner in otherOwners)
                {
                    var theirWorkingSets = _mediator.Send(new GetWorkingSetsForUserAngular.Request(owner)).Result;
                    var theirMatchingWorkingSet = theirWorkingSets.Items.First(x => x.ReferenceId == workingSet.ReferenceId);
                    if (theirWorkingSets.Items.Where(x => x.Id != theirMatchingWorkingSet.Id).Any(x => string.Equals(x.Name.Trim(), requestName.Trim(), StringComparison.CurrentCultureIgnoreCase)))
                    {
                        return Alert.Failure(owner.DisplayName+ " already has a working set with this name.");
                    }
                }
            }

            foreach (var ws in workingSetsWithSameReferenceId)
            {
                ws.Name = requestName;
                _mediator.SaveToSqlServer(ws);
            }

            if (otherOwners.Count == 0)
            {
                return Alert.Success("The Working Set was successfully renamed.");
            }

            return Alert.Success("The Working Set was successfully renamed for you and "+otherOwners.Select(x=>x.DisplayName).ToList().CombineAsEnglishSentence());
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var workingSet = _mediator.GetWorkingSet(request.WorkingSet.Id); // checked

            return Update(workingSet, request.Name);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string Name { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(WorkingSet))]
            public SelectedValueWithId WorkingSet { get; set; } = new SelectedValueWithId();
        }
    }
}