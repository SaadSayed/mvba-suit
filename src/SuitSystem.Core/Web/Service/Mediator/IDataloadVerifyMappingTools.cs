using System.Collections.Generic;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Service.Mediator
{
    public interface IDataloadVerifyMappingTools
    {
        void MapMissingOtherCodes(JurisdictionDataloadMappingCodes jurisdictionDataloadMappingCodes, List<ConvertedClientFileInfo.MissingCode> missingCodes, IHaveOtherUnhandledCodes model, ClientSharedFields clientSharedFields);
        void MapMissingPropertyTypeCodes(JurisdictionDataloadMappingCodes jurisdictionDataloadMappingCodes, List<ConvertedClientFileInfo.MissingCode> missingCodes, IHaveMissingPropertyTypeCodes model);
        void MapMissingSubjurisdictionCodes(JurisdictionDataloadMappingCodes jurisdictionDataloadMappingCodes, List<ConvertedClientFileInfo.MissingCode> missingCodes, IHaveMissingSubjurisdictionCodes model, Jurisdiction jurisdiction);
        void PopulateCommonModelFields(IDataloadVerifyModel model, Jurisdiction jurisdiction, ClientSoftwareType clientSoftwareType);
    }
}