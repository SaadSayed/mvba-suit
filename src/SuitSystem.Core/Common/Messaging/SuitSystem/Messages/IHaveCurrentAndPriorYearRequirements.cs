namespace SuitSystem.Core.Common.Messaging.SuitSystem.Messages
{
    public interface IHaveCurrentAndPriorYearRequirements
    {
        int CurrentYear { get; }
        string CurrentYearRequirement { get; }
        string PriorYearRequirement { get; }
        bool SpecificYearSelection { get; }
    }
}