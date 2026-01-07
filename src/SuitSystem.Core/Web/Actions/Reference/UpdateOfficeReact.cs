using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateOfficeReact : RequestHandler<UpdateOfficeReact.Request, ReactResponseModel<OfficeReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateOfficeReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<OfficeReactModel> Update(Office office, IHavePopulateOfficeFieldsReact request)
        {
            var populateAlert = _mediator.Send(new PopulateOfficeReact.Request(request, office)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<OfficeReactModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(office);

            var alert = notification.BuildAlert<Office>(Operation.Save);

            var model = _mediator.Send(new ConvertToOfficeReactModel.Request(office)).Result;
            return new ReactResponseModel<OfficeReactModel>(model, alert);
        }

        protected override ReactResponseModel<OfficeReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<OfficeReactModel>(null, alert);
            }

            var office = _mediator.GetOffice(request.Id); // checked

            return Update(office, request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<OfficeReactModel>>, IHavePopulateOfficeFieldsReact
        {
            [TsNotNull, NotNull, ValidationType(typeof(Office), FieldValidationType.DomainTypeId)]
            public string Id { get; set; } = "";
            [TsNotNull]
            public string Name { get; set; } = "";
            [TsNotNull]
            // ReSharper disable once AssignNullToNotNullAttribute
            public RequestPhoneModel PhoneNumber { get; set; } = null;
            [TsNull]
            public RequestPhoneModel FaxNumber { get; set; }
            [TsNull]
            public RequestPhoneModel AlternatePhoneNumber { get; set; }
            [TsNotNull]
            public RequestUsAddressModel MailingAddress { get; set; } = new RequestUsAddressModel();
            [TsNull]
            public RequestUsAddressModel ShippingAddress { get; set; }
            [TsNull]
            public string Comment { get; set; }
            [TsNotNull]
            public string OfficeTypeKey { get; set; } = "";
        }
    }
}