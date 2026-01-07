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
    public sealed class UpdateOfficeAngular : RequestHandler<UpdateOfficeAngular.Request, AngularResponseModel<OfficeAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateOfficeAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<OfficeAngularModel> Update(Office office, IHavePopulateOfficeFieldsAngular request)
        {
            var populateAlert = _mediator.Send(new PopulateOfficeAngular.Request(request, office)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<OfficeAngularModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(office);

            var alert = notification.BuildAlert<Office>(Operation.Save);

            var model = _mediator.Send(new ConvertToOfficeAngularModel.Request(office)).Result;
            return new AngularResponseModel<OfficeAngularModel>(model, alert);
        }

        protected override AngularResponseModel<OfficeAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<OfficeAngularModel>(null, alert);
            }

            var office = _mediator.GetOffice(request.Id); // checked

            return Update(office, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<OfficeAngularModel>>, IHavePopulateOfficeFieldsAngular
        {
            [TsNotNull, NotNull, ValidationType(typeof(Office), FieldValidationType.DomainTypeId)]
            public string Id { get; set; } = "";
            [TsNotNull]
            public string Name { get; set; } = "";
            [TsNotNull]
            // ReSharper disable once AssignNullToNotNullAttribute
            public AngularPhoneModel PhoneNumber { get; set; } = null;
            [TsNull]
            public AngularPhoneModel FaxNumber { get; set; }
            [TsNull]
            public AngularPhoneModel AlternatePhoneNumber { get; set; }
            [TsNotNull]
            public FlatUsAddressModel MailingAddress { get; set; } = new FlatUsAddressModel();
            [TsNull]
            public FlatUsAddressModel ShippingAddress { get; set; }
            [TsNull]
            public string Comment { get; set; }
            [TsNotNull]
            public string OfficeTypeKey { get; set; } = "";
        }
    }
}