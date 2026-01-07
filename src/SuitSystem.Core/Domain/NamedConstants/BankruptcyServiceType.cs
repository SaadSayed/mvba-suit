using System;
using System.Linq;

using JetBrains.Annotations;

using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class BankruptcyServiceType : NamedConstant<BankruptcyServiceType>
	{
		public static readonly BankruptcyServiceType ElectronicNotification = new BankruptcyServiceType("electronic", "CM/ECF Electronic Notification", x => x == Constants.ParticipantDescriptions.Trustee || x == Constants.ParticipantDescriptions.USTrustee);
		public static readonly BankruptcyServiceType Fax = new BankruptcyServiceType("fax", "Fax", x => false);
		[DefaultKey]
		public static readonly BankruptcyServiceType Mail = new BankruptcyServiceType("mail", "First Class U.S. Mail", x => x == Constants.ParticipantDescriptions.Debtor || x == Constants.ParticipantDescriptions.ClaimsAgent);

		private BankruptcyServiceType(string key, string description, Func<string, bool> isDefaultForParticipantType)
		{
			Description = description;
			IsDefaultForParticipantType = isDefaultForParticipantType;
			Add(key, this);
		}

		public string Description { get; }
		private Func<string, bool> IsDefaultForParticipantType { get; }

		[CanBeNull]
		public static BankruptcyServiceType GetDefaultFor(string participantType)
		{
			return GetAll().FirstOrDefault(x => x.IsDefaultForParticipantType(participantType));
		}
	}
}