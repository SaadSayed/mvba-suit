namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveServedDefendantsWithoutAnswers
	{
		bool HasServedDefendantsWithoutAnswers { get; set; }
		string ServedDefendants { get; set; }
	}
}