using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class ListBankruptcyCaseTractsReact : RequestHandler<ListBankruptcyCaseTractsReact.Request, ReactResponseListModel<BankruptcyTractReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListBankruptcyCaseTractsReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseListModel<BankruptcyTractReactModel> Get(BankruptcyCase bankruptcyCase)
        {

            var items = bankruptcyCase.BankruptcyTracts
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(x=>_mediator.Send(new ConvertToBankruptcyTractReactModel.Request(x)).Result)
                .ToList();
            return new ReactResponseListModel<BankruptcyTractReactModel>(items, Alert.Empty());
        }

        protected override ReactResponseListModel<BankruptcyTractReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseListModel<BankruptcyTractReactModel>(null, alert);
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.BankruptcyCaseId);  // checked
            return Get(bankruptcyCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseListModel<BankruptcyTractReactModel>>
        {
            public Request(string bankruptcyCaseId)
            {
                BankruptcyCaseId = bankruptcyCaseId;
            }
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string BankruptcyCaseId { get; }
        }
    }
}