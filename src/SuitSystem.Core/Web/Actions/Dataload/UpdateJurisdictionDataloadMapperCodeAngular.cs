using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class UpdateJurisdictionDataloadMapperCodeAngular : RequestHandler<UpdateJurisdictionDataloadMapperCodeAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateJurisdictionDataloadMapperCodeAngular(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private Alert Update(Request request)
        {
            var dataloadCodeKey = _mediator.Send(new GetJurisdictionDataloadCodeKey.Request(request.Id)).Result;
            var mappingCodes = _mediator.GetJurisdictionDataloadMappingCodes(dataloadCodeKey.JurisdictionKey);
            var notification = Notification.Empty;
            foreach (var item in request.Items)
            {
                if (item.TheirCode is null)
                {
                    notification.Add(Notification.ErrorFor($"Their Code cannot be blank for Our Code {item.OurCode}"));
                    continue;
                }

                if (string.IsNullOrEmpty(item.OurCode) && !item.Ignore)
                {
                    notification.Add(dataloadCodeKey.MappingCodeType == MappingCodeType.SubjurisdictionMappingCode
                        ? Notification.ErrorFor($"Our Subjurisdiction cannot be blank for Their Code {item.TheirCode}")
                        : Notification.ErrorFor($"Our Code cannot be blank for Their Code {item.TheirCode}"));

                    continue;
                }

                if (string.IsNullOrEmpty(item.StringMatchType.Key))
                {
                    return Alert.Failure("String Match Type cannot be blank");
                }

                if (dataloadCodeKey.MappingCodeType == MappingCodeType.SubjurisdictionMappingCode || dataloadCodeKey.MappingCodeType == MappingCodeType.PropertyTypeMappingCode)
                {
                    dataloadCodeKey.MappingCodeType.GetDataMappingCodes(mappingCodes)
                        .Where(x => x.JurisdictionKey == dataloadCodeKey.JurisdictionKey && x.TheirCode == item.TheirCode)
                        .ForEach(x => x.Ignore = true);
                }
                else
                {
                    var combinedMappingCodes = MappingCodeType.BankruptcyMappingCode.GetDataMappingCodes(mappingCodes)
                        .Concat(MappingCodeType.HoldMappingCode.GetDataMappingCodes(mappingCodes))
                        .Concat(MappingCodeType.CommentMappingCode.GetDataMappingCodes(mappingCodes))
                        .Concat(MappingCodeType.PaidIndicatorMappingCode.GetDataMappingCodes(mappingCodes))
                        .Concat(MappingCodeType.CancelIndicatorMappingCode.GetDataMappingCodes(mappingCodes))
                        .Concat(MappingCodeType.SuitCauseMappingCode.GetDataMappingCodes(mappingCodes));

                    combinedMappingCodes
                        .Where(x => x.JurisdictionKey == dataloadCodeKey.JurisdictionKey && x.TheirCode == item.TheirCode)
                        .ForEach(x => x.Ignore = true);
                }

                var mappingCode = MappingCodeType.GetFor(request.MappingCodeType).GetDataMappingCodes(mappingCodes).FirstOrDefault(x => x.JurisdictionKey == dataloadCodeKey.JurisdictionKey && x.TheirCode == item.TheirCode);
                if (mappingCode is null)
                {
                    notification.Add(Notification.ErrorFor($"The mapping code with Our Code: {item.OurCode} and Their Code: {item.TheirCode} was not found in the system."));
                    continue;
                }

                mappingCode.OurCode = item.OurCode;
                mappingCode.OurOtherCode = item.OurOtherCode;
                mappingCode.TheirCode = item.TheirCode;
                mappingCode.MatchType = StringMatchType.GetFor(item.StringMatchType.Key);
                mappingCode.Ignore = item.Ignore;
                mappingCode.Comment = item.Comment;
            }

            if (!notification.IsValid)
            {
                return notification.ToAlert();
            }

            _ravenDbSaveService.Save(mappingCodes);
            return Alert.Success("Successfully updated the dataload mapping codes");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Update(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<JurisdictionDataloadMapperCodeComponentModel> Items { get; set; } = new List<JurisdictionDataloadMapperCodeComponentModel>();
            [TsNotNull, NotNull, ValidationType(typeof(MappingCodeType))]
            public string MappingCodeType { get; set; } = "";
            [TsNotNull, NotNull]
            public string Id { get; set; } = "";
        }
    }
}