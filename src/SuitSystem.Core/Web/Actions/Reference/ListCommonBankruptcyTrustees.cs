using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListCommonBankruptcyTrustees : RequestHandler<ListCommonBankruptcyTrustees.Request, ReactResponseListModel<CommonBankruptcyTrusteeListItemModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListCommonBankruptcyTrustees(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CommonBankruptcyTrusteeListItemModel GetCommonBankruptcyTrusteeListItemModel(CommonBankruptcyTrustee x)
        {
            return new CommonBankruptcyTrusteeListItemModel
            {
                Id = x.Id.ToString(),
                Name = x.Name,
                Address = _mediator.Send(new ConvertToReactUsAddressModel.Request(x.Address)).Result,
                Phone = _mediator.Send(new ConvertToReactPhoneModel.Request(x.Phone)).Result,
                Fax = _mediator.Send(new ConvertToReactPhoneModel.Request(x.Fax)).Result,
                Email = x.Email ?? ""
            };
        }

        protected override ReactResponseListModel<CommonBankruptcyTrusteeListItemModel> Handle(Request request)
        {
            var commonBankruptcyTrustees = _mediator.GetAllCommonBankruptcyTrustees()
                .OrderBy(x => x.Name)
                .Select(GetCommonBankruptcyTrusteeListItemModel)
                .ToList();
            return new ReactResponseListModel<CommonBankruptcyTrusteeListItemModel>(commonBankruptcyTrustees, Alert.Success(""));
        }

        [ExportTsInterface, TsIgnoreBase, System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<CommonBankruptcyTrusteeListItemModel>>
        {
        }
    }
}