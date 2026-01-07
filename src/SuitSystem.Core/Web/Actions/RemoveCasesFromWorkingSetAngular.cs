using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class RemoveCasesFromWorkingSetAngular : RequestHandler<RemoveCasesFromWorkingSetAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public RemoveCasesFromWorkingSetAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Remove(WorkingSet workingSet, IReadOnlyCollection<Case> ids)
        {

            var workingSetContainer = workingSet.WorkingSetType.GetWorkingSetContainer(_mediator, workingSet.ReferenceId);

            if (workingSetContainer is null)
            {
                return Alert.Failure("Cannot reorder cases when the working set doesn't exist.");
            }

            var casesWithError = _mediator.Send(new RemoveMultipleCasesFromWorkingSet.Request(ids, workingSetContainer)).Result;
            Alert alert;
            if (!casesWithError.Item2.IsValid)
            {
                var message = casesWithError.Item2.ToString();
                alert = string.IsNullOrEmpty(message) ? Alert.Failure("One or more cases cannot be deleted.") : Alert.Failure(message);
            }
            else
            {
                alert = ids.Count == 1 ? Alert.Success(Operation.RemoveFromWorkingSet.GetMessage(typeof(Case))) : Alert.Success(Operation.RemoveMultipleFromWorkingSet.GetMessage(typeof(Case)));
            }

            var request = new NormalizeCaseDisplayOrderNumbersAngular.Request
            {
                Id = workingSet.Id.ToString(),
                SortOrder = workingSetContainer.GetOrderedCases().Select(x => x.Id.ToString()).ToList()
            };
            if (request.SortOrder.Any())
            {
                _mediator.Send(request).Wait();
            }

            _mediator.SaveToSqlServer(workingSet);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var workingSet = _mediator.GetWorkingSet(request.Id); // checked

            var cases = new HashSet<Case>();
            foreach (var id in request.ItemIds)
            {
                var @case = _mediator.TryGetSuitCase(id); // checked
                cases.Add(@case);
            }

            return Remove(workingSet, cases);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(Case))]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ItemIds { get; set; } = new List<string>();
            [TsNotNull, NotNull, ValidationType(typeof(WorkingSet))]
            public string Id { get; set; } = "";
        }
    }
}