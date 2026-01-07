using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListBankruptcyPacerNameCorrections : RequestHandler<ListBankruptcyPacerNameCorrections.Request, ReactResponseListModel<BankruptcyPacerNameCorrectionListItemModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListBankruptcyPacerNameCorrections(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private static BankruptcyPacerNameCorrectionListItemModel GetBankruptcyPacerNameCorrectionListItemModel(BankruptcyPacerNameCorrection x)
        {
            return new BankruptcyPacerNameCorrectionListItemModel
            {
                Id = x.Id.ToString(),
                PacerName = x.PacerName,
                CorrectedName = x.CorrectedName
            };
        }

        protected override ReactResponseListModel<BankruptcyPacerNameCorrectionListItemModel> Handle(Request request)
        {
            var items = _mediator.GetAllBankruptcyPacerNameCorrections()
                .OrderBy(x => x.PacerName)
                .Select(GetBankruptcyPacerNameCorrectionListItemModel)
                .ToList();
            return new ReactResponseListModel<BankruptcyPacerNameCorrectionListItemModel>(items, Alert.Success(""));
        }

        [ExportTsInterface, TsIgnoreBase, System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<BankruptcyPacerNameCorrectionListItemModel>>
        {
        }
    }
}