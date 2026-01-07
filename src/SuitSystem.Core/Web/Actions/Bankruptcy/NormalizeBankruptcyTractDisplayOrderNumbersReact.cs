using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class NormalizeBankruptcyTractDisplayOrderNumbersReact : RequestHandler<NormalizeBankruptcyTractDisplayOrderNumbersReact.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public NormalizeBankruptcyTractDisplayOrderNumbersReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Normalize(BankruptcyCase bankruptcyCase, IReadOnlyList<int> bankruptcyTracts)
        {
            var notification = DoSort(bankruptcyCase, bankruptcyTracts);

            return notification.IsValid ? Alert.Success("Bankruptcy Tracts were successfully ordered.") : Alert.Failure(notification.ToString());
        }

        private Notification DoSort(BankruptcyCase bankruptcyCase, IReadOnlyList<int> bankruptcyTractIds)
        {
            bankruptcyCase.BankruptcyTracts.NormalizeDisplayOrderNumbers();
            for (var i = 0; i < bankruptcyTractIds.Count; i++)
            {
                var tract = bankruptcyCase.BankruptcyTracts.First(y => y.Id == bankruptcyTractIds[i]);
                tract.DisplayOrderNumber = i + 1;
            }

            var alert = _mediator.SaveToSqlServer(bankruptcyCase);
            return alert.ToNotification();
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var bankruptcyTractIds = new List<int>();
            var bankruptcyCases = new HashSet<BankruptcyCase>();
            foreach (var id in request.SortOrder)
            {
                var bankruptcyTract = _mediator.GetBankruptcyTract(id); // checked
                bankruptcyCases.Add(bankruptcyTract.BankruptcyCase);
                bankruptcyTractIds.Add(bankruptcyTract.Id);
            }
            if (bankruptcyCases.Count > 1)
            {
                return Alert.Failure("All Tracts must be in the same Bankruptcy Case.");
            }

            return Normalize(bankruptcyCases.Single(), bankruptcyTractIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(BankruptcyTract)), ValidationFieldLabel("Bankruptcy Tract")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> SortOrder { get; set; } = new List<string>();
        }
    }
}