using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
    public class ReportOutputType : NamedConstant<ReportOutputType>
	{
		public static readonly ReportOutputType StoreToRavenDb = new ReportOutputType("ravendb", null);
		public static readonly ReportOutputType Csv = new ReportOutputType("csv", "text/csv");
		[DefaultKey]
		public static readonly ReportOutputType Docx = new ReportOutputType("docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document");
		private ReportOutputType(string key, string mimeType)
		{
			MimeType = mimeType;
			Add(key, this);
			Add("."+key, this);
		}

		public string MimeType { get; }
	}
}