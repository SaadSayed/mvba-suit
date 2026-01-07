namespace SuitSystem.Core.Web.ActionFilters.LastActions
{

    public interface IHaveSaleTractAfterActionFieldsWithReason : IHaveSaleTractAfterActionFields
    {
        string Reason { get; }
    }
}