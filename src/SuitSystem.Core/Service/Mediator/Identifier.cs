namespace SuitSystem.Core.Service.Mediator
{

    public class Identifier
	{
        protected Identifier()
        {
        }

		public Identifier(string keyOrDatabaseId)
		{
			if (int.TryParse(keyOrDatabaseId, out var databaseId))
			{
				Id = databaseId;
			}
			else
			{
				Key = keyOrDatabaseId;
			}
		}

		public Identifier(int databaseId)
		{
			Id = databaseId;
		}

		public int Id { get; set; }
		public string Key { get; set; }

		public bool HasKey => !(Key is null);
		public bool HasId => Id > 0;

        public override string ToString()
        {
            return HasId ? Id.ToString() : Key;
        }
    }
}