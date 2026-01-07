using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Core.Domain
{
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class NonMvbaAttorney : Component<NonMvbaAttorney>, IHaveAttorneyForText
	{
		public virtual string AttorneysForText => "Attorney for"; // external attorney

        [CanBeNull]
		public virtual Address Address { get; set; }
		[ComponentKey]
        [CanBeNull]
        public virtual string BarNumber { get; set; }
        [CanBeNull]
        public virtual string EmailAddress { get; set; }
        [CanBeNull]
        public virtual Phone Fax { get; set; }
        [CanBeNull]
        public virtual string FirmName { get; set; }
		[ComponentKey]
        [CanBeNull]
        public virtual string Name { get; set; }
		[CanBeNull]
        public virtual Phone Phone { get; set; }
        [CanBeNull]
        public virtual string EFileTexasServiceContactGuid { get; set; }
        [CanBeNull]
        public virtual string EFileTexasServiceContactEmail { get; set; }
		public virtual DateTime? EFileTexasServiceContactLastUpdated { get; set; }

		public virtual bool IsValid()
		{
			return !string.IsNullOrEmpty(Name) || !string.IsNullOrEmpty(FirmName);
		}
	}
}