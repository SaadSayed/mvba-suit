using System;
using System.Collections.Generic;
using System.Linq;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Common.Dataload
{
	public class MappingCodeType : NamedConstant<MappingCodeType>
	{
		[DefaultKey]
		public static readonly MappingCodeType SubjurisdictionMappingCode = new MappingCodeType("subjurisdictionMappingCode", "subjurisdiction", "Subjurisdiction", mappingCodes => mappingCodes.SubjurisdictionMappingCodes, (mediator, key) => mediator.Send(new GetOurCodeKeyValuesForSubjurisdictionsOfJurisdiction.Request(key)).Result, 1, ClientSoftwareType.TrueAutomation, ClientSoftwareType.Gds, ClientSoftwareType.SouthwestData, ClientSoftwareType.TheSoftwareGroup, ClientSoftwareType.CapitalAppraisalGroup, ClientSoftwareType.Act1, ClientSoftwareType.PAndA, ClientSoftwareType.NetData, ClientSoftwareType.SpindleMedia, ClientSoftwareType.Magna, ClientSoftwareType.Mavsi);
		public static readonly MappingCodeType HoldMappingCode = new MappingCodeType("holdMappingCode", "hold", "Hold", mappingCodes => mappingCodes.HoldMappingCodes, (mediator, key) => GetOurCodeKeyValuesForAllHoldTypes(mediator), 2, ClientSoftwareType.TrueAutomation, ClientSoftwareType.Gds, ClientSoftwareType.SouthwestData, ClientSoftwareType.TheSoftwareGroup, ClientSoftwareType.Act1, ClientSoftwareType.PAndA, ClientSoftwareType.NetData, ClientSoftwareType.Magna);
		public static readonly MappingCodeType CommentMappingCode = new MappingCodeType("commentMappingCode", "comment", "Comment", mappingCodes => mappingCodes.CommentMappingCodes, (mediator, key) => null, 3, ClientSoftwareType.TrueAutomation, ClientSoftwareType.Gds, ClientSoftwareType.SouthwestData, ClientSoftwareType.TheSoftwareGroup, ClientSoftwareType.Magna, ClientSoftwareType.NetData);
		public static readonly MappingCodeType PropertyTypeMappingCode = new MappingCodeType("propertyTypeMappingCode", "property type", "Property Type", mappingCodes => mappingCodes.PropertyTypeMappingCodes, (mediator, key) => GetOurCodeKeyValuesForAllPropertyAccountTypes(), 4, ClientSoftwareType.TrueAutomation, ClientSoftwareType.Gds, ClientSoftwareType.SouthwestData, ClientSoftwareType.TheSoftwareGroup, ClientSoftwareType.CapitalAppraisalGroup, ClientSoftwareType.Act1, ClientSoftwareType.PAndA, ClientSoftwareType.NetData, ClientSoftwareType.SpindleMedia, ClientSoftwareType.Magna, ClientSoftwareType.Mavsi);
		public static readonly MappingCodeType BankruptcyMappingCode = new MappingCodeType("bankruptcyMappingCode", "bankruptcy", "Bankruptcy", mappingCodes => mappingCodes.BankruptcyMappingCodes, (mediator, key) => null, 5, ClientSoftwareType.TrueAutomation, ClientSoftwareType.Gds, ClientSoftwareType.SouthwestData, ClientSoftwareType.TheSoftwareGroup);
		public static readonly MappingCodeType PaidIndicatorMappingCode = new MappingCodeType("paidIndicatorMappingCode", "paid indicator", "Paid Indicator", mappingCodes => mappingCodes.PaidIndicatorCodes, (mediator, key) => GetOurCodeKeyValuesForAllPaidIndicatorTypes(), 6, ClientSoftwareType.TrueAutomation, ClientSoftwareType.Gds, ClientSoftwareType.SouthwestData, ClientSoftwareType.TheSoftwareGroup, ClientSoftwareType.PAndA, ClientSoftwareType.SpindleMedia, ClientSoftwareType.Magna, ClientSoftwareType.Mavsi);
		public static readonly MappingCodeType CancelIndicatorMappingCode = new MappingCodeType("cancelIndicatorMappingCode", "cancel indicator", "Cancel Indicator", mappingCodes => mappingCodes.CancelIndicatorCodes, (mediator, key) => GetOurCodeKeyValuesForAllCancelIndicatorTypes(), 7, ClientSoftwareType.TrueAutomation, ClientSoftwareType.Gds, ClientSoftwareType.SouthwestData);
		public static readonly MappingCodeType SuitCauseMappingCode = new MappingCodeType("causeMappingCode", "cause", "Cause", mappingCodes => mappingCodes.CauseMappingCodes, (mediator, key) => null, 8, ClientSoftwareType.Gds, ClientSoftwareType.TheSoftwareGroup, ClientSoftwareType.TrueAutomation);

		private MappingCodeType(string key, string errorDescription, string description, Func<JurisdictionDataloadMappingCodes, IList<DataloadMappingCode>> getDataMappingCodes, Func<IMediator, string, List<KeyValue>> getOurCodeOptions, int displayOrderNumber, params ClientSoftwareType [] clientsThatUseTheseCodes)
		{
			ErrorDescription = errorDescription;
			Description = description;
			GetDataMappingCodes = getDataMappingCodes;
			GetOurCodeOptions = getOurCodeOptions;
			DisplayOrderNumber = displayOrderNumber;
			ClientsThatUseTheseCodes = clientsThatUseTheseCodes;
			Add(key, this);
		}

		public string ErrorDescription { get; }
		public string Description { get; }
		public Func<JurisdictionDataloadMappingCodes, IList<DataloadMappingCode>> GetDataMappingCodes { get; }
		public Func<IMediator, string, List<KeyValue>> GetOurCodeOptions { get; }
		public int DisplayOrderNumber { get; }
		public ClientSoftwareType[] ClientsThatUseTheseCodes { get; }

		

		private static List<KeyValue> GetOurCodeKeyValuesForAllCancelIndicatorTypes()
		{
			return CancelIndicatorType.GetAll()
				.Select(x => new KeyValue(x.DataloadFileCode, $"{x.Description} ({x.DataloadFileCode})"))
				.ToList();
		}

		
		private static List<KeyValue> GetOurCodeKeyValuesForAllPropertyAccountTypes()
		{
			return PropertyAccountType.GetAll()
				.OrderBy(x => x.DisplayOrderNumber)
				.Select(x => new KeyValue(x.DataloadFileCode, $"{x.Description} ({x.DataloadFileCode})"))
				.ToList();
		}

		
		private static List<KeyValue> GetOurCodeKeyValuesForAllHoldTypes(IMediator mediator)
		{
			return mediator.GetAllHolds(x => x.Priority)
				.Where(x => !x.ReportingOnly)
				.Where(x => x.IsDataload)
				.Where(x => !x.HoldCode.IsNullOrEmpty(true))
				.Select(x => new KeyValue(x.HoldCode, $"{x.Name}  ({x.HoldCode})"))
				.ToList();
		}

		
		private static List<KeyValue> GetOurCodeKeyValuesForAllPaidIndicatorTypes()
		{
			return PaidIndicatorType.GetAll()
				.Select(x => new KeyValue(x.DataloadFileCode, $"{x.Description} ({x.DataloadFileCode})"))
				.ToList();
		}
	}
}