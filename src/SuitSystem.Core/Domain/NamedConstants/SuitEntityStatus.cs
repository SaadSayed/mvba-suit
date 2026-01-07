using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class SuitEntityStatus : NamedConstant<SuitEntityStatus>
	{
		[DefaultKey]
		public static readonly SuitEntityStatus Active = new SuitEntityStatus("active", "Active");
		public static readonly SuitEntityStatus Dismissed = new SuitEntityStatus("dismissed", "Dismissed");

		private SuitEntityStatus(string key, string description)
		{
			Description = description;
			Add(key, this);
		}

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string Description { get; }
	}
}