using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
    public class RollbackIndicatorType : NamedConstant<RollbackIndicatorType>
    {
        [DefaultKey]
        public static readonly RollbackIndicatorType No = new RollbackIndicatorType("N", "No");
        public static readonly RollbackIndicatorType Supplement = new RollbackIndicatorType("S", "Supplement");
        public static readonly RollbackIndicatorType TaxRollback = new RollbackIndicatorType("T", "Tax Rollback");

        private RollbackIndicatorType(string key, string description)
        {
            Description = description;
            Add(key, this);
        }

        public string Description { get; }
    }
}