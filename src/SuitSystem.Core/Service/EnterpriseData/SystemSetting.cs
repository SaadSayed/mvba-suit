using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Messaging;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Service.EnterpriseData
{
	[RavenDbCollectionName("SystemSetting")]
	public class SystemSetting : IHaveStringId
	{
		public string Id => Name.ToFullyQualifiedRavenDbId<SystemSetting>();
		public string Value { get; set; }
		public string Name { get; set; }
	}

    [ExportTsInterface]
    public class SystemSettings : IHaveAlert
    {
        public static class Keys
        {
            public static readonly string CanEFile = nameof(CanEFile);
        }

        public bool IsTestServer { get; set; }
        public bool EFilingIsEnabled { get; set; }
        public Alert Alert { get; set; } = Alert.Empty();
    }
}