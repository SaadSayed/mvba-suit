using MvbaCore;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class ClaimantType : NamedConstant<ClaimantType>
    {
        public static readonly ClaimantType PotentialClaimant = new ClaimantType("potentialclaimant", "Potential Claimant", 2);
        public static readonly ClaimantType Claimant = new ClaimantType("claimant", "Claimant", 1);
        public static readonly ClaimantType Both = new ClaimantType("both", "Both", 3);

        private ClaimantType(string key, string description, int displayOrderNumber)
        {
            Description = description;
            DisplayOrderNumber = displayOrderNumber;
            Add(key, this);
        }

        public string Description { get; }
        public int DisplayOrderNumber { get; }
    }
}