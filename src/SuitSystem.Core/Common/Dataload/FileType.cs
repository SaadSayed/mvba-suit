using System;
using System.IO;

using JetBrains.Annotations;

using MvbaCore;
using MvbaCore.Services;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Web.Actions.Dataload;

namespace SuitSystem.Core.Common.Dataload
{
	public class FileType : NamedConstant<FileType>
	{
		public const string EnterpriseDataloadCsvLineEnding = "^@^@^";

		public static readonly FileType Mapout = new FileType(null,"Mapout", "mapout", 1, filePath => (Path.GetFileNameWithoutExtension(filePath)?.StartsWith("mapout", StringComparison.CurrentCultureIgnoreCase) ?? false) && (GetFirstLine(filePath)?.EndsWith("\"")??false));

		public static readonly FileType TrueAutomation = new FileType(ClientSoftwareType.TrueAutomation, null, ClientSoftwareType.TrueAutomation.Key, 20, filePath => ".txt".Equals(Path.GetExtension(filePath), StringComparison.CurrentCultureIgnoreCase) && TrueAutomationDataColumn.IsEndOfLineIndex(GetLineLength(filePath)));
		public static readonly FileType TrueAutomationTotal = new FileType(ClientSoftwareType.TrueAutomation, "Total", null, 30, filePath => ".txt".Equals(Path.GetExtension(filePath), StringComparison.CurrentCultureIgnoreCase) && TrueAutomationTotalDataColumn.IsEndOfLineIndex(GetLineLength(filePath)), false);

		public static readonly FileType Gds = new FileType(ClientSoftwareType.Gds, null, ClientSoftwareType.Gds.Key, 40, filePath => ".txt".Equals(Path.GetExtension(filePath), StringComparison.CurrentCultureIgnoreCase) && GdsDataColumn.IsEndOfLineIndex(GetLineLength(filePath)) || ".csv".Equals(Path.GetExtension(filePath), StringComparison.CurrentCultureIgnoreCase) && GdsDataColumn.IsEndOfLineIndex(DataColumnTools.GetCsvFieldValues(GetFirstLine(filePath)).Length));

		public static readonly FileType SouthwestData = new FileType(ClientSoftwareType.SouthwestData, null, ClientSoftwareType.SouthwestData.Key, 50, filePath => SouthwestDataDataColumn.GetSubType(GetFirstLine(filePath)) != SouthwestDataDataColumn.SubType.Unknown);

		public static readonly FileType TheSoftwareGroup = new FileType(ClientSoftwareType.TheSoftwareGroup, null, ClientSoftwareType.TheSoftwareGroup.Key, 60, filePath => ".txt".Equals(Path.GetExtension(filePath), StringComparison.CurrentCultureIgnoreCase) && TheSoftwareGroupDataColumn.IsEndOfLineIndex(GetLineLength(filePath)));
		public static readonly FileType TheSoftwareGroupSplitAccountFile = new FileType(ClientSoftwareType.TheSoftwareGroup,"Split Accounts", null, 65, filePath => ".csv".Equals(Path.GetExtension(filePath), StringComparison.CurrentCultureIgnoreCase) && GetFirstLine(filePath).Equals(System.Collections.Generic.IEnumerableTExtensions.Join(GenerateSplitAccountsFileForTheSoftwareGroupAngular.ColumnsInOrder(),",")), false);

		public static readonly FileType CapitalAppraisalGroup = new FileType(ClientSoftwareType.CapitalAppraisalGroup, null, ClientSoftwareType.CapitalAppraisalGroup.Key, 70, filePath => ".txt".Equals(Path.GetExtension(filePath), StringComparison.CurrentCultureIgnoreCase) && CapitalAppraisalGroupDataColumn.IsEndOfLineIndex(GetLineLength(filePath)));
		public static readonly FileType CapitalAppraisalGroupTaxRecords = new FileType(ClientSoftwareType.CapitalAppraisalGroup, "Tax Records", null, 80, filePath => ".txt".Equals(Path.GetExtension(filePath), StringComparison.CurrentCultureIgnoreCase) && CapitalAppraisalGroupTaxRecordDataColumn.IsEndOfLineIndex(GetLineLength(filePath)), false);

		// ReSharper disable once PossibleNullReferenceException
		public static readonly FileType Act1 = new FileType(ClientSoftwareType.Act1, null, ClientSoftwareType.Act1.Key, 90, filePath => Path.GetFileName(filePath).StartsWith("flat505", StringComparison.CurrentCultureIgnoreCase) && Act1DataColumn.IsEndOfLineIndex(GetLineLength(filePath)));
		// ReSharper disable once PossibleNullReferenceException
		public static readonly FileType Act1TaxRecords = new FileType(ClientSoftwareType.Act1, "Tax Records", null, 100, filePath => Path.GetFileName(filePath).StartsWith("flat506", StringComparison.CurrentCultureIgnoreCase) && Act1TaxRecordDataColumn.IsEndOfLineIndex(GetLineLength(filePath)), false);

		public static readonly FileType NetData = new FileType(ClientSoftwareType.NetData, null, ClientSoftwareType.NetData.Key, 110, filePath => ".txt".Equals(Path.GetExtension(filePath), StringComparison.CurrentCultureIgnoreCase) && NetDataDataColumn.IsEndOfLineIndex(GetLineLength(filePath)));
		public static readonly FileType NetDataTaxRecords = new FileType(ClientSoftwareType.NetData, "Tax Records", null, 120, filePath => ".txt".Equals(Path.GetExtension(filePath), StringComparison.CurrentCultureIgnoreCase) && NetDataTaxRecordDataColumn.IsEndOfLineIndex(GetLineLength(filePath)), false);

		public static readonly FileType PAndAParcelOwnership = new FileType(ClientSoftwareType.PAndA, null, ClientSoftwareType.PAndA.Key, 130, filePath => filePath.Contains("ParcelOwnership") && PAndAParcelOwnershipFileDataColumn.IsEndOfLineIndex(GetLineLength(filePath)));
		public static readonly FileType PAndATaxRecords = new FileType(ClientSoftwareType.PAndA, "Tax Records", null, 140, filePath => filePath.Contains("Tax") && PAndATaxFileDataColumn.IsEndOfLineIndex(GetLineLength(filePath)), false);
		public static readonly FileType PAndAMineralValues = new FileType(ClientSoftwareType.PAndA, "Mineral Values", null, 150, filePath => filePath.Contains("MineralValues") && PAndAParcelMineralValueFileDataColumn.IsEndOfLineIndex(GetLineLength(filePath)), false);
		public static readonly FileType PAndAOwnershipCollectionCodes = new FileType(ClientSoftwareType.PAndA, "Ownership Collection Codes", null, 160, filePath => filePath.Contains("OwnershipCollectionCodes") && PAndAOwnershipCollectionCodeFileDataColumn.IsEndOfLineIndex(GetLineLength(filePath)), false);
				
		public static readonly FileType SpindleMedia = new FileType(ClientSoftwareType.SpindleMedia, null, ClientSoftwareType.SpindleMedia.Key, 200, filePath => ".DAT".Equals(Path.GetExtension(filePath), StringComparison.CurrentCultureIgnoreCase) && SpindleMediaDataColumn.IsEndOfLineIndex(GetLineLength(filePath)));
		public static readonly FileType SpindleMediaTaxRecords = new FileType(ClientSoftwareType.SpindleMedia, "Tax Records", null, 210, filePath => ".DAT".Equals(Path.GetExtension(filePath), StringComparison.CurrentCultureIgnoreCase) && SpindleMediaTaxRecordDataColumn.IsEndOfLineIndex(GetLineLength(filePath)), false);
        public static readonly FileType SpindleMediaSplitAccountFile = new FileType(ClientSoftwareType.SpindleMedia, "Split Accounts", null, 220, MatchesSpindleMediaSplitAccountsFile, false);

        private static bool MatchesSpindleMediaSplitAccountsFile(string filePath)
        {
            var extension = Path.GetExtension(filePath);
            if (!".csv".Equals(extension, StringComparison.CurrentCultureIgnoreCase))
            {
                return false;
            }
            var actual = GetFirstLine(filePath);
            var expected = System.Collections.Generic.IEnumerableTExtensions.Join(GenerateSplitAccountsFileForSpindleMediaAngular.ColumnsInOrder(), ",");
            return actual.Equals(expected);
        }

        public static readonly FileType Magna = new FileType(ClientSoftwareType.Magna, null, ClientSoftwareType.Magna.Key, 250, filePath => GetFirstLine(filePath).EndsWith("+") && MagnaTypeADataColumn.IsEndOfLineIndex(GetLineLength(filePath)));

		public static readonly FileType MavsiDelinquent = new FileType(ClientSoftwareType.Mavsi, "LAWDAR", ClientSoftwareType.Mavsi.Key, 270, filePath => MavsiDelinquentDataColumn.IsEndOfLineIndex(GetLineLength(filePath)));
        public static readonly FileType MavsiCurrent = new FileType(ClientSoftwareType.Mavsi, "LAWCAR", null, 271, filePath => MavsiCurrentDataColumn.IsEndOfLineIndex(GetLineLength(filePath)), false);

        public static readonly FileType Unknown = new FileType(null, "Unknown", "unknownfiletype", int.MaxValue, filePath => true, false);

		private FileType([CanBeNull] ClientSoftwareType clientSoftwareType, [CanBeNull] string key, string url, int testOrder, Func<string, bool> isMatch, bool showOnListPage = true)
		{
            ClientSoftwareType = clientSoftwareType;
            Description = (clientSoftwareType?.Description??"")+(key is null ? "" : " "+key);
			Url = url;
			TestOrder = testOrder;
			IsMatch = isMatch;
			ShowOnListPage = showOnListPage;
            Add((clientSoftwareType?.Key??"") + (key??""), this);
        }

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
        public ClientSoftwareType ClientSoftwareType { get; }
        public string Description { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string Url { get; }
		public int TestOrder { get; }
		public Func<string, bool> IsMatch { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public bool ShowOnListPage { get; }

		private static int GetLineLength(string filePath)
		{
			var lineLength = GetFirstLine(filePath).Length;
			return lineLength;
		}

		public static string GetFirstLine(string filePath)
		{
            var fileSystemService = IoCUtility.GetInstance<IFileSystemService>();
            using (var reader = new StreamReader(fileSystemService.OpenRead(filePath)))
            {
                var firstLine = reader.ReadLine();
                return firstLine ?? "";
            }
		}
	}
}