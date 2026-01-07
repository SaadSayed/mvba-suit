namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	public interface IHaveDataLoadDetails
	{
		string DataLoadDate { get; set; }
		string DataLoadFileName { get; set; }
	}

	public class DataLoadDetails : IHaveDataLoadDetails
	{
		public string DataLoadDate { get; set; }
		public string DataLoadFileName { get; set; }
	}
}