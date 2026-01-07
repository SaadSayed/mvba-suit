namespace SuitSystem.Core.Domain.Mappings
{
	public class KeyEntityMap<T> : DomainEntityMap<T>
		where T : KeyEntity<T>
	{
		public const int KeyMaxLength = 255;

		protected KeyEntityMap()
		{
			Map(x => x.Key, "[Key]").Length(KeyMaxLength);
		}
	}

}