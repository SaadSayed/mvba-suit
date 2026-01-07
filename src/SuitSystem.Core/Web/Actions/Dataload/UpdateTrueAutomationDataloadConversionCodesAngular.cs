using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class UpdateTrueAutomationDataloadConversionCodesAngular : RequestHandler<UpdateTrueAutomationDataloadConversionCodesAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateTrueAutomationDataloadConversionCodesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return _mediator.Send(new UpdateDataloadConversionCodes.Request(request.JurisdictionKey, request.MissingSubjurisdictionCodes, request.MissingPropertyTypeCodes, request)).Result;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IDataloadCodeUpdateModel, IHaveMissingSubjurisdictionCodes, IHaveMissingPropertyTypeCodes, IHaveOtherUnhandledCodes
        {
            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
            public string JurisdictionKey { get; set; } = "";
            [TsNull, ValidationType(typeof(ClientSoftwareType))]
            public string ClientSoftwareType { get; set; }
            public IList<CodeWithMappingOptionsModel> MissingPropertyTypeCodes { get; set; } = new List<CodeWithMappingOptionsModel>();

            public IList<CodeWithMappingOptionsModel> MissingSubjurisdictionCodes { get; set; } = new List<CodeWithMappingOptionsModel>();
            public IList<CodeWithMappingOptionsModel> OtherUnhandledCodes { get; set; } = new List<CodeWithMappingOptionsModel>();
        }
    }
}