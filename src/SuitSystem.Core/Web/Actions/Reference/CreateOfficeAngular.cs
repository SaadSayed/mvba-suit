using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class CreateOfficeAngular : RequestHandler<CreateOfficeAngular.Request, AngularResponseModel<OfficeAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateOfficeAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<OfficeAngularModel> Save(IHavePopulateOfficeFieldsAngular request)
        {
            var office = new Office();
            
            var populateAlert = _mediator.Send(new PopulateOfficeAngular.Request(request, office)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<OfficeAngularModel>(null, populateAlert);
            }

            var allOffices = _mediator.GetAllOffices().ToList();
            if (allOffices.Any(x => x.Key == office.Key))
            {
                return new AngularResponseModel<OfficeAngularModel>(null, Notification.ErrorFor("There is already an office with this name.").ToAlert()); // Name -> Key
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
            return Save(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<OfficeAngularModel>>, IHavePopulateOfficeFieldsAngular
        {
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