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
    public sealed class ListBankruptcyAttorneysReact : RequestHandler<ListBankruptcyAttorneysReact.Request, ReactResponseListModel<BankruptcyAttorneyReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListBankruptcyAttorneysReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseListModel<BankruptcyAttorneyReactModel> Get(BankruptcyCase bankruptcyCase)
        {

            var items = bankruptcyCase.Attorneys
                .OrderBy(x => x.DisplayOrderNumber)
                .Where(x=>!x.IsProSe)
                .Select(x=>_mediator.Send(new ConvertToBankruptcyAttorneyReactModel.Request(x)).Result)
                .ToList();
            return new ReactResponseListModel<BankruptcyAttorneyReactModel>(items, Alert.Empty());
        }

        protected override ReactResponseListModel<BankruptcyAttorneyReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseListModel<BankruptcyAttorneyReactModel>(null, alert);
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.BankruptcyCaseId);  // checked
            return Get(bankruptcyCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseListModel<BankruptcyAttorneyReactModel>>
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