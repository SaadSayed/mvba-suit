using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class SetupSplitSuitTractAngular : RequestHandler<SetupSplitSuitTractAngular.Request, SplitTractListAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupSplitSuitTractAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SplitTractListAngularModel Edit(Tract tract)
        {
            var items = tract.TractPropertyAccounts
                .Select(GetTractPropertyAccountListItemModel)
                .ToList();
            var splitTractListModel = new SplitTractListAngularModel(items)
            {
                IsDeactivated = tract.Inactive || tract.Case.Inactive,
                TractNumber = tract.DisplayOrderNumber,
                AccountNumber = tract.AccountNumber
            };
            return splitTractListModel;
        }

        private static TractPropertyAccountListItemAngularModel GetTractPropertyAccountListItemModel(TractPropertyAccount x)
        {
            return new TractPropertyAccountListItemAngularModel
            {
                Id = x.Id,
                TractId = x.Tract.Id,
                AccountNumber = x.AccountNumber,
                GeoNumber = x.GeoNumber,
                JurisdictionName = x.Jurisdiction.ContractSortName
            };
        }

        protected override SplitTractListAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SplitTractListAngularModel
                {
                    Alert = alert
                };
            }

            var tract = _mediator.GetTract(request.TractId); // checked

            return Edit(tract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SplitTractListAngularModel>
        {
            public Request(string tractId)
            {
                TractId = tractId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Tract))]
            public string TractId { get; }
        }
    }
}