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
    public sealed class RemoveSaleCasesAngular : RequestHandler<RemoveSaleCasesAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public RemoveSaleCasesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Remove(Sale sale, IReadOnlyCollection<Case> ids)
        {
            var result = _mediator.Send(new RemoveMultipleCasesFromWorkingSet.Request(ids, sale)).Result;

            Alert alert;
            if (!result.Item2.IsValid)
            {
                var message = result.ToString();
                alert = string.IsNullOrEmpty(message) ? Alert.Failure("One or more cases cannot be removed from the sale, as one or more tracts are associated with the sale.") : Alert.Failure(message);
            }
            else
            {
                alert = ids.Count == 1 ? Alert.Success(Operation.RemoveFromWorkingSet.GetMessage(typeof(Case))) : Alert.Success(Operation.RemoveMultipleFromWorkingSet.GetMessage(typeof(Case)));
            }

            _mediator.Send(new NormalizeSaleCaseDisplayOrderNumbersAngular.Request
            {
                Id = sale.Id.ToString(),
                SortOrder = sale.GetOrderedCases().Select(x => x.Id.ToString()).ToList()
            }).Wait();
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var sale = _mediator.GetSale(request.Id); // checked

            var cases = new HashSet<Case>();
            foreach (var id in request.ItemIds)
            {
                var @case = _mediator.TryGetSuitCase(id); // checked
                cases.Add(@case);
            }

            return Remove(sale, cases);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(Case)), ValidationFieldLabel("Case")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ItemIds { get; set; } = new List<string>();
            [TsNotNull, NotNull, ValidationType(typeof(Sale))]
            public string Id { get; set; } = "";
        }
    }
}