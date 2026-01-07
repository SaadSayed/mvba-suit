namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class BaseJsonEditModel : BaseJsonViewModel, IHaveValidation
    {
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }

    public class BaseJsonEditModelWithNavigation : BaseJsonEditModel, IHaveAngularPreviousNext
    {
        public PreviousNext Next { get; set; }
        public PreviousNext Previous { get; set; }
    }

    public interface IHaveAngularPreviousNext
    {
        PreviousNext Next { get; }
        PreviousNext Previous { get; }
    }
}