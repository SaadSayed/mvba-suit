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
    public sealed class UpdateLawOfficerAngular : RequestHandler<UpdateLawOfficerAngular.Request, AngularResponseModel<LawOfficerAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateLawOfficerAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<LawOfficerAngularModel> Update(LawOfficer lawOfficer, IHavePopulateLawOfficerFieldsAngular request)
        {

            var populateAlert = _mediator.Send(new PopulateLawOfficerAngular.Request(lawOfficer, request)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<LawOfficerAngularModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(lawOfficer);
            var alert = notification.BuildAlert<LawOfficer>(Operation.Save);
            var model = _mediator.Send(new ConvertToLawOfficerAngularModel.Request(lawOfficer)).Result;
            return new AngularResponseModel<LawOfficerAngularModel>(model, alert);
        }
        
        protected override AngularResponseModel<LawOfficerAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<LawOfficerAngularModel>(null, alert);
            }

            var lawOfficer = _mediator.GetLawOfficer(request.Id); // checked

            return Update(lawOfficer, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<LawOfficerAngularModel>>, IHavePopulateLawOfficerFieldsAngular
        {
            public AddressRequestModel Address { get; set; } = new AddressRequestModel();
            [TsNull]
            public string Comment { get; set; }
            [TsNotNull]
            public string Name { get; set; } = "";
            [TsNull]
            public string ContactName { get; set; }
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithId County { get; set; } = new DropDownListRequestModelHavingSelectedValueWithId();
            [TsNull]
            public string DeputyName { get; set; }
            [TsNull]
            public AngularPhoneModel Fax { get; set; } = new AngularPhoneModel();
            [TsNotNull, NotNull, ValidationType(typeof(LawOfficer))]
            public string Id { get; set; } = "";
            [TsNull]
            public AngularPhoneModel Phone { get; set; } = new AngularPhoneModel();
            public bool IsServiceOfficer { get; set; }
        }
    }
}