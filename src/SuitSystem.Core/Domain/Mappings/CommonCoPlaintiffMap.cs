using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class CommonCoPlaintiffMap : DomainEntityMap<CommonCoPlaintiff>
	{
		public const int NameMaxLength = 255;
		public const int ContactPersonNameMaxLength = 255;
		public const int ContactPersonTitleMaxLength = 255;
		public const int JudgmentLanguageMaxLength = 2000;
		public const int PetitionLanguageMaxLength = 2000;

		public CommonCoPlaintiffMap()
		{
			Map(x => x.Name).Length(NameMaxLength);
			Map(x => x.ContactPersonName).Length(ContactPersonNameMaxLength);
			Map(x => x.ContactPersonTitle).Length(ContactPersonTitleMaxLength);
			Map(x => x.IncludeInJudgment);
			Map(x => x.IncludeInLetters);
			Map(x => x.IncludeInPetition);
			Map(x => x.ScheduleDisplayType)
				.CustomType(typeof(NamedConstantUserType<ScheduleDisplayType>));
			Map(x => x.JudgmentLanguage).Length(JudgmentLanguageMaxLength);
			Map(x => x.PetitionLanguage).Length(PetitionLanguageMaxLength);
			Component(x => x.Address);
			Map(x => x.Inactive);
			References(x => x.CoPlaintiffType);
			HasManyToMany(x => x.Counties)
				.Cascade.SaveUpdate()
				.Table("CommonCoPlaintiffCounty");
			HasMany(x => x.AmountTypes)
				.Cascade.SaveUpdate();
		}
	}
}