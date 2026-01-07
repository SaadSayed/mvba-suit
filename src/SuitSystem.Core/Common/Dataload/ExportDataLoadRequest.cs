using System;

namespace SuitSystem.Core.Common.Dataload
{
	[Serializable]
	public class ExportDataLoadRequest
	{
		public string CsvFilePath { get; set; }
		public string PrimaryDataLoadEventKey { get; set; }
		public string SecondaryDataLoadEventKey { get; set; }
		public bool Differential { get; set; }
		public bool Debug { get; set; }
	}
}