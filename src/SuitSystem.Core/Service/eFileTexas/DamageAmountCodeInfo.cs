using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Service.eFileTexas
{
    public class DamageAmountCodeInfo : IEFileTexasCode
    {
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        public EFileTexasFilingType FilingType { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
    }
}