using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class SortBankruptcyTractsAngular : RequestHandler<SortBankruptcyTractsAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SortBankruptcyTractsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Sort(BankruptcyCase bankruptcyCase, IReadOnlyList<int> bankruptcyTractIds)
        {
            var alert = DoSort(bankruptcyCase, bankruptcyTractIds);

            return alert.IsSuccess() ? Alert.Success("Bankruptcy Tracts were successfully ordered") : Alert.Failure(alert.Text);
        }

        private Alert DoSort(BankruptcyCase bankruptcyCase, IReadOnlyList<int> bankruptcyTractIds)
        {
            bankruptcyCase.BankruptcyTracts.NormalizeDisplayOrderNumbers();
            for (var i = 0; i < bankruptcyTractIds.Count; i++)
            {
                var tract = bankruptcyCase.BankruptcyTracts.First(y => y.Id == bankruptcyTractIds[i]);
                tract.DisplayOrderNumber = i + 1;
            }

            var alert = _mediator.SaveToSqlServer(bankruptcyCase);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var bankruptcyCase = _mediator.GetBankruptcyCase(request.Id); // checked

            var bankruptcyTractIds = new List<int>();
            foreach (var id in request.SortOrder)
            {
                var bankruptcyTract = _mediator.GetBankruptcyTract(id); // checked
                if (bankruptcyTract.BankruptcyCase.Id != bankruptcyCase.Id)
                {
                    return Alert.Failure("Bankruptcy Case " + bankruptcyCase.Id + " does not have a tract with id " + id);
                }

                bankruptcyTractIds.Add(bankruptcyTract.Id);
            }

            return Sort(bankruptcyCase, bankruptcyTractIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string Id { get; set; } = "";
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(BankruptcyTract)), ValidationFieldLabel("Bankruptcy Tract")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> SortOrder { get; set; } = new List<string>();
        }
    }
}