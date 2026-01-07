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
    public sealed class ListCommonBankruptcyAttorneys : RequestHandler<ListCommonBankruptcyAttorneys.Request, ReactResponseListModel<CommonBankruptcyAttorneyListItemModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListCommonBankruptcyAttorneys(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CommonBankruptcyAttorneyListItemModel GetCommonBankruptcyAttorneyListItemModel(CommonBankruptcyAttorney x)
        {
            return new CommonBankruptcyAttorneyListItemModel
            {
                Id = x.Id.ToString(),
                Name = x.Name,
                FirmName = x.FirmName ?? "",
                Address = _mediator.Send(new ConvertToReactUsAddressModel.Request(x.Address)).Result,
                Email = x.Email ?? "",
                Phone = _mediator.Send(new ConvertToReactPhoneModel.Request(x.Phone)).Result,
                Fax = _mediator.Send(new ConvertToReactPhoneModel.Request(x.Fax)).Result
            };
        }

        protected override ReactResponseListModel<CommonBankruptcyAttorneyListItemModel> Handle(Request request)
        {
            var commonBankruptcyAttorneys = _mediator.GetAllCommonBankruptcyAttorneys()
                .OrderBy(x => x.Name)
                .Select(GetCommonBankruptcyAttorneyListItemModel)
                .ToList();
            return new ReactResponseListModel<CommonBankruptcyAttorneyListItemModel>
            {
                Items = commonBankruptcyAttorneys,
                Alert = Alert.Success("")
            };
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseListModel<CommonBankruptcyAttorneyListItemModel>>
        {
        }
    }
}