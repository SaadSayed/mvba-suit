namespace SuitSystem.Core.Web.Actions.Reference
{

    public interface IHaveUpdateBankruptcyCourtFields : IHavePopulateBankruptcyCourtFields
    {
        bool Inactive { get; set; }
    }
}