using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class BankruptcyCaseMap : DomainEntityMap<BankruptcyCase>
	{
		public const int CaseNumberMaxLength = 255;
		public const int CaseAlertMaxLength = 1000;
		public const int JudgeMaxLength = 255;

		public BankruptcyCaseMap()
		{
			Map(x => x.AssetType).CustomType(typeof(NamedConstantUserType<AssetType>));
			Map(x => x.CaseNumber).Length(CaseNumberMaxLength);
			Map(x => x.DateFiled);
			Map(x => x.CaseAlert).Length(CaseAlertMaxLength);
			References(x => x.CreatedBy);
			Map(x => x.CreateDate);
			Map(x => x.ChapterType)
				.CustomType(typeof(NamedConstantUserType<ChapterType>));
			Map(x => x.ChapterConversionDate);
			Map(x => x.Status)
				.CustomType(typeof(NamedConstantUserType<BankruptcyStatusType>));
			Map(x => x.StatusDate);
			Map(x => x.SuitsLastChecked);
			Map(x => x.TaxesLastChecked);
			Map(x => x.Hash);
			Map(x => x.Judge).Length(JudgeMaxLength);
			References(x => x.Court);
			References(x => x.SigningAttorney);
			HasMany(x => x.BankruptcyCaseHistory)
				.Cascade.All()
				.Inverse();
			HasMany(x => x.Attorneys)
				.OrderBy(nameof(BankruptcyAttorney.DisplayOrderNumber))
				.Cascade.None()
				.Inverse();
			HasMany(x => x.OtherBusinessNames)
				.OrderBy(nameof(AlternateBusinessName.DisplayOrderNumber))
				.Cascade.None()
				.Inverse();
			HasMany(x => x.Participants)
				.OrderBy(nameof(Participant.DisplayOrderNumber))
				.Cascade.None()
				.Inverse();
			HasMany(x => x.Claimants)
				.Cascade.None()
				.Inverse();
			HasMany(x => x.BankruptcyTracts)
				.Cascade.All()
				.Inverse();
			HasManyToMany(x => x.Cases)
				.Cascade.SaveUpdate()
				.Table("SuitBankruptcy");
		}
	}
}