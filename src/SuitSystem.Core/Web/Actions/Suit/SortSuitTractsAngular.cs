using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class SortSuitTractsAngular : RequestHandler<SortSuitTractsAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SortSuitTractsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Sort(Case @case, IReadOnlyList<int> ids)
        {
            var alert = DoSort(@case, ids);
            return alert.IsSuccess() ? Alert.Success("Tracts were successfully ordered") : Alert.Failure(alert.Text);
        }

        private Alert DoSort(Case @case, IReadOnlyList<int> sortOrder)
        {

            @case.Tracts.NormalizeDisplayOrderNumbers();
            for (var i = 0; i < sortOrder.Count; i++)
            {
                var tract = @case.Tracts.FirstOrDefault(y => y.Id == sortOrder[i]);
                if (!(tract is null))
                {
                    tract.DisplayOrderNumber = i + 1;
                }
            }

            var alert = _mediator.SaveToSqlServer(@case);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var @case = _mediator.GetSuitCase(request.Id); // checked

            var ids = new List<int>();
            foreach (var id in request.SortOrder)
            {
                var tract = _mediator.GetTract(id); // checked

                if (tract.Case.Id != @case.Id)
                {
                    return Alert.Failure("Case " + request.Id + " does not have a Tract with id " + id);
                }
                ids.Add(tract.Id);
            }
            return Sort(@case, ids);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Case), FieldValidationType.DomainTypeIdOrKey)]
            public string Id { get; set; } = "";
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(Tract)), ValidationFieldLabel("Tract")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> SortOrder { get; set; } = new List<string>();
        }
    }
}