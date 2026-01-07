using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;

namespace SuitSystem.Core.Service.EnterpriseData
{
	public class EnterprisePropertyAccountId
	{
		public string JurisdictionKey { get; }
		public string AccountNumber { get; }
		public string ControlNumber { get; }

		public EnterprisePropertyAccountId(string jurisdictionKey, string accountNumber)
		{
			JurisdictionKey = jurisdictionKey;
			AccountNumber = accountNumber;
            ControlNumber = PropertyAccount.TryCreateEnterprisePropertyAccountId(JurisdictionKey, AccountNumber) ?? "";

        }
		public EnterprisePropertyAccountId(string controlNumber)
        {
            ControlNumber = controlNumber;
			var parts = controlNumber.Split('_');
            if (parts.Length != 2)
            {
                return;
            }
			JurisdictionKey = parts[0];
			AccountNumber = parts[1];
		}

		public override string ToString()
		{
			return ControlNumber;
		}
	}
}