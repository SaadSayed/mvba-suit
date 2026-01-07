using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class BusinessStatus : NamedConstant<BusinessStatus>
	{
		[DefaultKey]
		public static readonly BusinessStatus Active = new BusinessStatus("active", "Active", "");
		public static readonly BusinessStatus InActive = new BusinessStatus("inactive", "Inactive", "Inactive");

		private BusinessStatus(string key, string description, string templateText)
		{
			Description = description;
			TemplateText = templateText;
			Add(key, this);
		}

		public string Description { get; }
		public string TemplateText { get; }
	}
}