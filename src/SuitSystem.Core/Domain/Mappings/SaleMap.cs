using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class SaleMap : DomainEntityMap<Sale>
	{
		public const int SaleLocationMaxLength = 255;
		public const int SaleTimeMaxLength = 255;
		public const int DeputySaleOfficerMaxLength = 255;

		public SaleMap()
		{
			Map(x => x.SaleDate);
			Map(x => x.SaleTime).Length(SaleTimeMaxLength);
			References(x => x.CreatedBy);
			Map(x => x.CreateDate);
			Map(x => x.SaleLocation).Length(SaleLocationMaxLength);
			References(x => x.County);
			Map(x => x.IssueDay);
			Map(x => x.IssueMonth);
			Map(x => x.IssueYear);
			Map(x => x.UseBlankDeputy);
			Map(x => x.ReturnDay);
			Map(x => x.ReturnMonth);
			Map(x => x.ReturnYear);
			Map(x => x.DeputySaleOfficer).Length(DeputySaleOfficerMaxLength);
			References(x => x.Newspaper);
			References(x => x.SaleOfficer);
			Map(x => x.PublicationDate1);
			Map(x => x.PublicationDate2);
			Map(x => x.PublicationDate3);
			HasMany(x => x.Cases)
				.OrderBy(nameof(SaleCase.DisplayOrderNumber))
				.Cascade.All()
				.Inverse();
			HasMany(x => x.Tracts)
				.OrderBy(nameof(SaleTract.DisplayOrderNumber))
				.Cascade.SaveUpdate()
				.Inverse();
			HasMany(x => x.SaleHistory)
				.Cascade.All()
				.Inverse();
			Map(x => x.SaleType)
				.CustomType(typeof(NamedConstantUserType<SaleType>));
		}
	}
}