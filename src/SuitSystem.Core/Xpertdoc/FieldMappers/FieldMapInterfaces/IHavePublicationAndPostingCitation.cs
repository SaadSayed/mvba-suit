namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHavePublicationAndPostingCitation
	{
		string CitationType { get; set; }
		string FirstPublicationDate { get; set; }
		bool IsCitationByPosting { get; set; }
		bool IsCitationByPublication { get; set; }
		string NewspaperName { get; set; }
		string SecondPublicationDate { get; set; }
	}
}