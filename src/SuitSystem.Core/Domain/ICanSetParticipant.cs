using JetBrains.Annotations;

namespace SuitSystem.Core.Domain
{
	internal interface ICanSetParticipant
	{
        [NotNull]
		Participant Participant { set; }
	}
}