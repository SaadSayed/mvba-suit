using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
    public class BankruptcyStatisticStatusType : NamedConstant<BankruptcyStatisticStatusType>
    {
        public static readonly BankruptcyStatisticStatusType Closed = new BankruptcyStatisticStatusType("closed", "Bankruptcy Closed", 5);
        public static readonly BankruptcyStatisticStatusType Discharged = new BankruptcyStatisticStatusType("discharged", "Debtor Discharged", 3);
        public static readonly BankruptcyStatisticStatusType Dismissed = new BankruptcyStatisticStatusType("dismissed", "Bankruptcy Dismissed", 4);
        public static readonly BankruptcyStatisticStatusType Filed = new BankruptcyStatisticStatusType("filed", "Bankruptcy Filed", 1);
        public static readonly BankruptcyStatisticStatusType PlanConfirmed = new BankruptcyStatisticStatusType("planconfirmed", "Plan Confirmed", 2);
        public static readonly BankruptcyStatisticStatusType Reinstated = new BankruptcyStatisticStatusType("reinstated", "Bankruptcy Reinstated", 6);

        private BankruptcyStatisticStatusType(string key, string description, int displayOrderNumber)
        {
            Description = description;
            DisplayOrderNumber = displayOrderNumber;
            Add(description, this);
            Add(key, this);
        }
        public string Description { get; }
        public int DisplayOrderNumber { get; }
    }
}