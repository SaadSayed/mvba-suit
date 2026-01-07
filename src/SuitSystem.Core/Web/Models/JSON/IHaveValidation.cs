namespace SuitSystem.Core.Web.Models.JSON
{
    public interface IHaveValidation
    {
        ValidationModel Validation { get; set; }
        string ClassName { get; set; }
    }

    public interface IAmValidatable
    {
    }
}