using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Service.Uploads
{
    [ExportTsInterface]
	public class KeyAndDescription
	{
        public KeyAndDescription()
        :this("","")
        {
            // for json
        }

        public KeyAndDescription(string key, string description)
		{
			Key = key;
			Description = description;
		}

		public string Description { get; set; }
		public string Key { get; set; }
	}
}