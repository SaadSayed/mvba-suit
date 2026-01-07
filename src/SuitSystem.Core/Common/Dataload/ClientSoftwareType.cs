using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MvbaCore;

namespace SuitSystem.Core.Common.Dataload
{
	public class ClientSharedFields : NamedConstant<ClientSharedFields>
	{
		public static readonly ClientSharedFields TrueAutomation = new ClientSharedFields(ClientSoftwareType.TrueAutomation, MappingCodeType.HoldMappingCode, MappingCodeType.CommentMappingCode, MappingCodeType.CancelIndicatorMappingCode, MappingCodeType.PaidIndicatorMappingCode, MappingCodeType.BankruptcyMappingCode, MappingCodeType.SuitCauseMappingCode);
		public static readonly ClientSharedFields Gds = new ClientSharedFields(ClientSoftwareType.Gds, MappingCodeType.HoldMappingCode, MappingCodeType.CommentMappingCode, MappingCodeType.CancelIndicatorMappingCode, MappingCodeType.PaidIndicatorMappingCode, MappingCodeType.BankruptcyMappingCode, MappingCodeType.SuitCauseMappingCode);
		public static readonly ClientSharedFields SouthwestData = new ClientSharedFields(ClientSoftwareType.SouthwestData);
		public static readonly ClientSharedFields TheSoftwareGroup = new ClientSharedFields(ClientSoftwareType.TheSoftwareGroup, MappingCodeType.HoldMappingCode, MappingCodeType.CommentMappingCode, MappingCodeType.PaidIndicatorMappingCode, MappingCodeType.BankruptcyMappingCode, MappingCodeType.SuitCauseMappingCode);
		public static readonly ClientSharedFields CapitalAppraisalGroup = new ClientSharedFields(ClientSoftwareType.CapitalAppraisalGroup);
		public static readonly ClientSharedFields Act1 = new ClientSharedFields(ClientSoftwareType.Act1);
		public static readonly ClientSharedFields NetData = new ClientSharedFields(ClientSoftwareType.NetData);
		public static readonly ClientSharedFields PAndA = new ClientSharedFields(ClientSoftwareType.PAndA, MappingCodeType.HoldMappingCode, MappingCodeType.PaidIndicatorMappingCode);
		public static readonly ClientSharedFields SpindleMedia = new ClientSharedFields(ClientSoftwareType.SpindleMedia);
		public static readonly ClientSharedFields Magna = new ClientSharedFields(ClientSoftwareType.Magna, MappingCodeType.HoldMappingCode, MappingCodeType.CommentMappingCode, MappingCodeType.PaidIndicatorMappingCode);
		public static readonly ClientSharedFields Mavsi = new ClientSharedFields(ClientSoftwareType.Mavsi);

		// ReSharper disable once SuggestBaseTypeForParameter
		private ClientSharedFields(ClientSoftwareType clientSoftwareType, params MappingCodeType[] codeTypesThatComeFromTheSameClientField)
		{
			Add(clientSoftwareType.Key, this);
			CodeTypesThatComeFromTheSameClientField = codeTypesThatComeFromTheSameClientField;
		}

		public MappingCodeType[] CodeTypesThatComeFromTheSameClientField { get; }
	}

	public class ClientSoftwareType : NamedConstant<ClientSoftwareType>
	{
		public static readonly ClientSoftwareType TrueAutomation = new ClientSoftwareType("trueautomation", "True Automation", false);
		public static readonly ClientSoftwareType Gds = new ClientSoftwareType("gds", "GDS");
		public static readonly ClientSoftwareType SouthwestData = new ClientSoftwareType("swdata", "Southwest Data");
		public static readonly ClientSoftwareType TheSoftwareGroup = new ClientSoftwareType("tsg", "The Software Group");
		public static readonly ClientSoftwareType CapitalAppraisalGroup = new ClientSoftwareType("capapp", "Capital Appraisal Group");
		public static readonly ClientSoftwareType Act1 = new ClientSoftwareType("act1", "ACT1");
		public static readonly ClientSoftwareType NetData = new ClientSoftwareType("netdata", "NetData");
		public static readonly ClientSoftwareType PAndA = new ClientSoftwareType("panda", "P&A");
		public static readonly ClientSoftwareType SpindleMedia = new ClientSoftwareType("spindlemedia", "SpindleMedia");
		public static readonly ClientSoftwareType Magna = new ClientSoftwareType("magna", "Magna");
		public static readonly ClientSoftwareType Mavsi = new ClientSoftwareType("mavsi", "Morgan Ad Valorem Services Inc");

		private ClientSoftwareType([NotNull] string key, [NotNull] string description, bool hasStringMatchType=true)
		{
			if (!key.Equals(description, StringComparison.CurrentCultureIgnoreCase))
			{
				Add(description, this);
			}
			Add(key, this);
			Description = description;
			HasStringMatchType = hasStringMatchType;
		}

		public List<MappingCodeType> GetMappingCodes
		{
			get
			{
				return MappingCodeType
					.GetAll()
					.Where(x => x.ClientsThatUseTheseCodes.Contains(this))
					.OrderBy(x => x.DisplayOrderNumber)
					.ToList();
			}
		}
		public bool HasStringMatchType { get; }
        [NotNull]
		public string Description { get; }
	}
}