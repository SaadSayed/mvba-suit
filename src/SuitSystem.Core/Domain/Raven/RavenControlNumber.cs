using JetBrains.Annotations;

using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Domain.Raven
{

    public class RavenControlNumber
	{

		public RavenControlNumber([NotNull] string caseControlNumber, [NotNull] string itemControlNumber)
		{
			CaseControlNumber = caseControlNumber;
			ControlNumber = itemControlNumber;
			if (HasCaseControlNumber && HasControlNumber)
			{
				ControlNumber = caseControlNumber +"_"+ itemControlNumber;
			}
		}
		public RavenControlNumber(string controlNumber)
		{
			ControlNumber = controlNumber;
			if (HasControlNumber)
			{
				CaseControlNumber = controlNumber.Substring(0, GetNewControlNumber.ControlNumberLength);
			}
		}

		public RavenControlNumber()
		{
		}

		public static explicit operator RavenControlNumber(string controlNumber) => new RavenControlNumber(controlNumber);

		public string ControlNumber { get; set; }
		public string CaseControlNumber { get; set; }
		public bool HasControlNumber => !(ControlNumber is null) && ControlNumber.Length >= GetNewControlNumber.ControlNumberLength;
		public bool HasCaseControlNumber => !(CaseControlNumber is null) && CaseControlNumber.Length == GetNewControlNumber.ControlNumberLength;

		public override string ToString()
		{
			return ControlNumber;
		}
	}
}