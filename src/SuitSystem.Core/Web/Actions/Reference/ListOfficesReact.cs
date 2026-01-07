using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListOfficesReact : RequestHandler<ListOfficesReact.Request, ReactResponseListModel<OfficeReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListOfficesReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseListModel<OfficeReactModel> GetOffices()
        {
            var offices = _mediator.GetAllOffices()
                .Select(office=> _mediator.Send(new ConvertToOfficeReactModel.Request(office)).Result)
                .ToList();
            return new ReactResponseListModel<OfficeReactModel>(offices, Alert.Empty());
        }
        
        protected override ReactResponseListModel<OfficeReactModel> Handle(Request request)
        {
            return GetOffices();
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<OfficeReactModel>>
        {
        }
    }
}