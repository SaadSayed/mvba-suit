namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveMobileHomeLien
	{
		bool HasMobileHomeLien { get; set; }
		string MobileHomeYearsDue { get; set; }
		decimal MobileHomeTotalDue { get; set; }
	}
}