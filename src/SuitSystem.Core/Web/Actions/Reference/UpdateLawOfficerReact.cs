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
    public sealed class UpdateLawOfficerReact : RequestHandler<UpdateLawOfficerReact.Request, ReactResponseModel<LawOfficerReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateLawOfficerReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<LawOfficerReactModel> Update(LawOfficer lawOfficer, IHavePopulateLawOfficerFieldsReact request)
        {

            var populateAlert = _mediator.Send(new PopulateLawOfficerReact.Request(lawOfficer, request)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<LawOfficerReactModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(lawOfficer);
            var alert = notification.BuildAlert<LawOfficer>(Operation.Save);
            var model = _mediator.Send(new ConvertToLawOfficerReactModel.Request(lawOfficer)).Result;
            return new ReactResponseModel<LawOfficerReactModel>(model, alert);
        }
        
        protected override ReactResponseModel<LawOfficerReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<LawOfficerReactModel>(null, alert);
            }

            var lawOfficer = _mediator.GetLawOfficer(request.Id); // checked

            return Update(lawOfficer, request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<LawOfficerReactModel>>, IHavePopulateLawOfficerFieldsReact
        {
            public RequestUsAddressModel Address { get; set; } = new RequestUsAddressModel();
            [TsNull]
            public string Comment { get; set; }
            [TsNotNull]
            public string Name { get; set; } = "";
            [TsNull]
            public string ContactName { get; set; }
            [TsNull]
            public string DeputyName { get; set; }
            [TsNull]
            public RequestPhoneModel Fax { get; set; } = new RequestPhoneModel();
            [TsNotNull, NotNull, ValidationType(typeof(LawOfficer))]
            public string Id { get; set; } = "";
            [TsNull]
            public RequestPhoneModel Phone { get; set; } = new RequestPhoneModel();
            public bool IsServiceOfficer { get; set; }
        }
    }
}