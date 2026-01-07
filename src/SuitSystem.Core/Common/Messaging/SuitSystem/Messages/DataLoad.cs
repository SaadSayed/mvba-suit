using System;
using System.Text;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Extensions;

namespace SuitSystem.Core.Common.Messaging.SuitSystem.Messages
{
	public class DataLoad
	{
		public DateTime? DateLoaded { get; set; }
        [CanBeNull]
		public string DataLoadFileName { get; set; }
		public string DataloadKey { get; set; }

		public string JurisdictionKey { get; set; }
		public DateTime DateReceived { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string Source { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string TypeOfFile { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string LoadComments { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string WorkflowStatusComments { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string Status { get; set; }
		public DateTime FileDate { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string YearsInFile { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string PurposeOfFile { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public decimal? TotalBaseTaxAmount { get; set; }

		public int Hash => ToString().GetHashCode();

		public override string ToString()
		{
			var hashString = new StringBuilder();
//			hashString.AppendLine(!(DateLoaded is null) ? DateLoaded.ToString() : ""); // when loaded into ravendb
			hashString.AppendLine(DataLoadFileName ?? "");
			hashString.AppendLine(DataloadKey??"");
			hashString.AppendLine(JurisdictionKey ?? "");
			hashString.AppendLine(DateReceived.ConvertToUTCDateTimeIfTimeZoneIsNotUTC().Date.ToString("d"));
			hashString.AppendLine(Source ?? "");
			hashString.AppendLine(TypeOfFile ?? "");
			hashString.AppendLine(LoadComments ?? "");
			hashString.AppendLine(WorkflowStatusComments ?? "");
			hashString.AppendLine(Status ?? "");
			hashString.AppendLine(FileDate.ConvertToUTCDateTimeIfTimeZoneIsNotUTC().Date.ToString("d"));
			hashString.AppendLine(YearsInFile ?? "");
			hashString.AppendLine(PurposeOfFile ?? "");
			hashString.AppendLine(!(TotalBaseTaxAmount is null) ? TotalBaseTaxAmount.ToString() : "");
			return hashString.ToString();
		}
	}
}