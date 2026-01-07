using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Models;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.DropDownLists
{
    [UsedImplicitly]
    public sealed class GetBankruptcyFileTypesReact : RequestHandler<GetBankruptcyFileTypesReact.Request, ReactResponseListModel<KeyAndDescriptionReactModel>>
    {
        private readonly IMediator _mediator;

        public GetBankruptcyFileTypesReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override ReactResponseListModel<KeyAndDescriptionReactModel> Handle(Request request)
        {
            var values = FileUploadCaseType.BankruptcyCase.GetFileTypes(_mediator)
                .Select(x => new KeyAndDescriptionReactModel(x))
                .ToList();
            return new ReactResponseListModel<KeyAndDescriptionReactModel>(values, Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<KeyAndDescriptionReactModel>>
        {
        }
    }
}