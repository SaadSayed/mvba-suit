using JetBrains.Annotations;

namespace SuitSystem.Core.Domain
{
	public interface ICanSetCase
	{
        [NotNull]
		Case Case { set; }
	}

    public interface ICanSetLegalDocument
	{
        [NotNull]
		LegalDocument LegalDocument { set; }
	}

	public interface ICanSetStateCourt
	{
        // can be null on some, not null on others
		StateCourt StateCourt { set; }
	}

	public interface ICanSetUser
	{
        [NotNull]
		User User { set; }
	}
}