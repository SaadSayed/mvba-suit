namespace SuitSystem.Core.Common.Dataload
{
	public class FileColumnDefinition
	{
		public string Key { get; }
		public string TheirFieldName { get; }
		public int Length { get; }
		public DataColumnContentType Type { get; }
		public int ZeroBasedFieldNumber { get; }
		public int ZeroBasedStartingColumn { get; }
		public bool IsDelimitedField { get; }
		public bool IsUsed { get; set; }

		/// <summary>
		/// for CSV file columns
		/// </summary>
		/// <param name="key"></param>
		/// <param name="theirFieldName"></param>
		/// <param name="length"></param>
		/// <param name="type"></param>
		/// <param name="zeroBasedFieldNumber"></param>
		public FileColumnDefinition(string key, string theirFieldName, int length, DataColumnContentType type, int zeroBasedFieldNumber, bool isUsed = false)
		: this(key, theirFieldName, length, type, zeroBasedFieldNumber+1, zeroBasedFieldNumber, isUsed)
		{
			IsDelimitedField = true;
		}
		
		public FileColumnDefinition(string key, string theirFieldName, int length, DataColumnContentType type, int oneBasedStartingColumn,int zeroBasedFieldNumber, bool isUsed=false)
		{
			Key = key;
			TheirFieldName = theirFieldName;
			Length = length;
			Type = type;
			ZeroBasedFieldNumber = zeroBasedFieldNumber;
			ZeroBasedStartingColumn = oneBasedStartingColumn-1;
            IsUsed = isUsed;
        }

	}
}