using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class ListSuitCasesLinkedToBankruptcyCaseReact : RequestHandler<ListSuitCasesLinkedToBankruptcyCaseReact.Request, ReactResponseListModel<KeyAndDescriptionReactModel>>
    {
        private readonly IMediator _mediator;


        [System.Diagnostics.DebuggerStepThrough]
        public ListSuitCasesLinkedToBankruptcyCaseReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private static ReactResponseListModel<KeyAndDescriptionReactModel> GetList(BankruptcyCase bankruptcyCase)
        {
            var items = bankruptcyCase.Cases
                .Select(x => new KeyAndDescriptionReactModel(x))
                .ToList();
            return new ReactResponseListModel<KeyAndDescriptionReactModel>(items, Alert.Empty());
        }

        protected override ReactResponseListModel<KeyAndDescriptionReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseListModel<KeyAndDescriptionReactModel>(null, alert);
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.BankruptcyCaseId); // checked
            return GetList(bankruptcyCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseListModel<KeyAndDescriptionReactModel>>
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