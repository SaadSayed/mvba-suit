using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class LegalAssistantMap : KeyEntityMap<LegalAssistant>
	{
		public const int NameMaxLength = 255;
		public const int LoginNameMaxLength = 255;
		public const int SignatureMaxLength = 255;
		public const int AliasMaxLength = 255;

		public LegalAssistantMap()
		{
			Map(x => x.Name).Length(NameMaxLength);
			Map(x => x.LoginName).Length(LoginNameMaxLength);
			Map(x => x.Signature).Length(SignatureMaxLength);
			Map(x => x.Alias).Length(AliasMaxLength);
			Map(x => x.Active);
			Map(x => x.EnterpriseId);
			Component(x => x.Phone)
				.ColumnPrefix(nameof(LegalAssistant.Phone));
			References(x => x.Office);
		}
	}
}