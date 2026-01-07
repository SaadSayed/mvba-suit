using System;

using SuitSystem.Core.Common.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class AttorneyModelForTemplates : IEquatable<AttorneyModelForTemplates>
	{
        public ContactDetails Address { get; set; }
		public string BarNumber { get; set; }
		public string EmailAddress { get; set; }
		public string FirmName { get; set; }
		public bool HasSignatureFont { get; set; }
		public bool IncludeSignatureFont { get; set; }
		public string Initials { get; set; }
		public string Name { get; set; }
		public PartiesRepresentedModelForTemplates PartiesRepresented { get; } = new PartiesRepresentedModelForTemplates();
        public string SignatureClientsRepresented => PartiesRepresentedWithIntervenorsAsSentence;
		public string SignatureClientsRepresentedExcludingPotentialIntervenors => PartiesRepresentedWithIntervenorsExcludingPotentialIntervenorsAsSentence;
		public string PhoneNumber { get; set; }
		public string FaxNumber { get; set; }
		public string SignatureFont { get; set; }
		public string SignatureName { get; set; }
		public string Email { get; set; }
		public string SignatureEmail { get; set; }
		public string ServiceContactEmail { get; set; }
		public bool HasServiceContactEmail { get; set; }
		public bool HasAddress { get; set; }
		public string Gender { get; set; }
		public string PartiesRepresentedAsSentence { get; set; }
		public string PartiesRepresentedWithIntervenorsAsSentence { get; set; }
		public string PartiesRepresentedWithIntervenorsExcludingPotentialIntervenorsAsSentence { get; set; }
		public string AttorneysForText { get; set; }
        public string PhoneNumberExtension { get; set; }

        public override bool Equals(object obj)
		{
            if (!(obj is AttorneyModelForTemplates other))
			{
				return false;
			}

			return Equals(other);
		}

		public override int GetHashCode()
		{
			unchecked
			{
				var hashCode = !(Address is null) ? Address.GetHashCode() : 0;
				hashCode = (hashCode * 397) ^ (!(BarNumber is null) ? BarNumber.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(EmailAddress is null) ? EmailAddress.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(FirmName is null) ? FirmName.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ HasSignatureFont.GetHashCode();
				hashCode = (hashCode * 397) ^ IncludeSignatureFont.GetHashCode();
				hashCode = (hashCode * 397) ^ (!(Initials is null) ? Initials.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(Name is null) ? Name.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(PartiesRepresented is null) ? PartiesRepresented.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(SignatureClientsRepresented is null) ? SignatureClientsRepresented.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(PhoneNumber is null) ? PhoneNumber.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(FaxNumber is null) ? FaxNumber.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(SignatureFont is null) ? SignatureFont.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(SignatureName is null) ? SignatureName.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(Email is null) ? Email.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(SignatureEmail is null) ? SignatureEmail.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(ServiceContactEmail is null) ? ServiceContactEmail.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ HasServiceContactEmail.GetHashCode();
				hashCode = (hashCode * 397) ^ HasAddress.GetHashCode();
				hashCode = (hashCode * 397) ^ (!(Gender is null) ? Gender.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(PartiesRepresentedAsSentence is null) ? PartiesRepresentedAsSentence.GetHashCode() : 0);
				return hashCode;
			}
		}

		public bool Equals(AttorneyModelForTemplates other)
		{
			if (other is null)
			{
				return false;
			}

			if (ReferenceEquals(this, other))
			{
				return true;
			}

			return BarNumber == other.BarNumber;
		}
	}
}