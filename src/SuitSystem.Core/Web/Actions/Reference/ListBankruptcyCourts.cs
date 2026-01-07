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
    public sealed class ListBankruptcyCourts : RequestHandler<ListBankruptcyCourts.Request, ReactResponseListModel<BankruptcyCourtListItemModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListBankruptcyCourts(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override ReactResponseListModel<BankruptcyCourtListItemModel> Handle(Request request)
        {
            var items = _mediator.GetAllBankruptcyCourts()
                .Where(x => !x.Inactive)
                .OrderBy(x => x.State.Description)
                .ThenBy(x => x.District)
                .ThenBy(x => x.Division)
                .ThenBy(x => x.City)
                .Select(GetBankruptcyCourtListItemModel)
                .ToList();
            return new ReactResponseListModel<BankruptcyCourtListItemModel>(items, Alert.Success(""));
        }

        private static BankruptcyCourtListItemModel GetBankruptcyCourtListItemModel(BankruptcyCourt x)
        {
            return new BankruptcyCourtListItemModel
            {
                Id = x.Id.ToString(),
                State = x.State.Description,
                District = x.District,
                Division = x.Division,
                City = x.City
            };
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<BankruptcyCourtListItemModel>>
        {
        }
    }
}