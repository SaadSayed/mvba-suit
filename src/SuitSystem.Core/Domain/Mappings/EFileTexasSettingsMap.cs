using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
    [UsedImplicitly]
    public sealed class EFileTexasSettingsMap : DomainEntityMap<EFileTexasSettings>
	{
		public const int PaymentAccountGuidMaxLength = 255; 

		public EFileTexasSettingsMap()
        {
            Map(x => x.PaymentAccountGuid).Length(PaymentAccountGuidMaxLength);
            Map(x => x.CountyConfiguration);
            Map(x => x.StateCourtId);
            Map(x => x.CountyId);
            Map(x => x.EFilingApi)
                .CustomType(typeof(NamedConstantUserType<EFilingApi>));
        }
    }
}