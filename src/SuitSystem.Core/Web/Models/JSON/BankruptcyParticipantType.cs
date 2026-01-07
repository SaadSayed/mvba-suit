using MvbaCore;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class BankruptcyParticipantType : NamedConstant<BankruptcyParticipantType>
    {
        [DefaultKey]
        public static readonly BankruptcyParticipantType Custom = new BankruptcyParticipantType("custom", "Custom");
        public static readonly BankruptcyParticipantType ClaimsAgent = new BankruptcyParticipantType("claims-agent", Core.Constants.ParticipantDescriptions.ClaimsAgent);
        public static readonly BankruptcyParticipantType Debtor = new BankruptcyParticipantType("debtor", Core.Constants.ParticipantDescriptions.Debtor);
        public static readonly BankruptcyParticipantType Trustee = new BankruptcyParticipantType("trustee", Core.Constants.ParticipantDescriptions.Trustee);
        public static readonly BankruptcyParticipantType USTrustee = new BankruptcyParticipantType("ustrustee", Core.Constants.ParticipantDescriptions.USTrustee);

        private BankruptcyParticipantType(string key, string description)
        {
            Description = description;
            Add(description, this);
            Add(key, this); // second wins
        }

        public string Description { get; }
    }
}