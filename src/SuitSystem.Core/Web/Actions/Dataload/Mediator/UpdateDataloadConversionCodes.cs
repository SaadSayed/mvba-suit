using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Dataload.Mediator
{
    [UsedImplicitly]
    public sealed class UpdateDataloadConversionCodes : RequestHandler<UpdateDataloadConversionCodes.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateDataloadConversionCodes(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private Alert Update(string jurisdictionKey, 
            IList<CodeWithMappingOptionsModel> missingSubjurisdictionCodes, 
            IList<CodeWithMappingOptionsModel> missingPropertyTypeCodes, 
            [CanBeNull] IHaveOtherUnhandledCodes otherUnhandledCodes)
        {
            var (jurisdiction, jurisdictionAlert) = _mediator.TryGetJurisdictionOrAlert(jurisdictionKey);
            if (jurisdiction is null)
            {
                return jurisdictionAlert;
            }

            var jurisdictionDataloadMappingCodes = _mediator.GetJurisdictionDataloadMappingCodes(jurisdiction.Key);

            _mediator.Send(new UpdateDataloadSubjurisdictionConversionCodes.Request(missingSubjurisdictionCodes, jurisdictionDataloadMappingCodes, jurisdiction)).Wait();
            _mediator.Send(new UpdateDataloadPropertyTypeConversionCodes.Request(missingPropertyTypeCodes, jurisdictionDataloadMappingCodes, jurisdiction)).Wait();

            if (!(otherUnhandledCodes is null))
            {
                var clientSoftwareType = ClientSoftwareType.GetFor(otherUnhandledCodes.ClientSoftwareType);
                if (clientSoftwareType is null)
                {
                    return Alert.GetIdInvalidForEnumAlert<ClientSoftwareType>(otherUnhandledCodes.ClientSoftwareType??"", "Client Software type");
                }

                var mappingCodes = clientSoftwareType.GetMappingCodes;

                if (mappingCodes.Contains(MappingCodeType.BankruptcyMappingCode))
                {
                    _mediator.Send(new UpdateDataloadBankruptcyConversionCodes.Request(otherUnhandledCodes.OtherUnhandledCodes, jurisdictionDataloadMappingCodes, jurisdiction)).Wait();
                }

                if (mappingCodes.Contains(MappingCodeType.CommentMappingCode))
                {
                    _mediator.Send(new UpdateDataloadCommentConversionCodes.Request(otherUnhandledCodes.OtherUnhandledCodes, jurisdictionDataloadMappingCodes, jurisdiction)).Wait();
                }

                if (mappingCodes.Contains(MappingCodeType.PaidIndicatorMappingCode))
                {
                    _mediator.Send(new UpdateDataloadPaidIndicatorConversionCodes.Request(otherUnhandledCodes.OtherUnhandledCodes, jurisdictionDataloadMappingCodes, jurisdiction)).Wait();
                }

                if (mappingCodes.Contains(MappingCodeType.CancelIndicatorMappingCode))
                {
                    _mediator.Send(new UpdateDataloadCancelIndicatorConversionCodes.Request(otherUnhandledCodes.OtherUnhandledCodes, jurisdictionDataloadMappingCodes, jurisdiction)).Wait();
                }

                if (mappingCodes.Contains(MappingCodeType.HoldMappingCode))
                {
                    _mediator.Send(new UpdateDataloadHoldConversionCodes.Request(otherUnhandledCodes.OtherUnhandledCodes, jurisdictionDataloadMappingCodes, jurisdiction)).Wait();
                }

                if (mappingCodes.Contains(MappingCodeType.SuitCauseMappingCode))
                {
                    _mediator.Send(new UpdateDataloadSuitCauseConversionCodes.Request(otherUnhandledCodes.OtherUnhandledCodes, jurisdictionDataloadMappingCodes, jurisdiction)).Wait();
                }
            }

            _ravenDbSaveService.Save(jurisdictionDataloadMappingCodes);
            return Alert.Success("Codes were saved. Re-verify.");
        }

        protected override Alert Handle(Request request)
        {
            return Update(request.JurisdictionKey, request.MissingSubjurisdictionCodes, request.MissingPropertyTypeCodes, request.OtherUnhandledCodes);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(string jurisdictionKey, 
                IList<CodeWithMappingOptionsModel> missingSubjurisdictionCodes, 
                IList<CodeWithMappingOptionsModel> missingPropertyTypeCodes,
                IHaveOtherUnhandledCodes otherUnhandledCodes = null)
            {
                JurisdictionKey = jurisdictionKey;
                MissingSubjurisdictionCodes = missingSubjurisdictionCodes;
                MissingPropertyTypeCodes = missingPropertyTypeCodes;
                OtherUnhandledCodes = otherUnhandledCodes;
            }

            public string JurisdictionKey { get; }
            public IList<CodeWithMappingOptionsModel> MissingSubjurisdictionCodes { get; }
            public IList<CodeWithMappingOptionsModel> MissingPropertyTypeCodes { get; }
            public IHaveOtherUnhandledCodes OtherUnhandledCodes { get; }
        }
    }
}