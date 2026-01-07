using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class CancelIndicatorType : NamedConstant<CancelIndicatorType>
	{
		public static readonly CancelIndicatorType Insolvent = new CancelIndicatorType("Insolvent", "Insolvent", "I");
		[DefaultKey]
		public static readonly CancelIndicatorType No = new CancelIndicatorType("No", "No", "N");
		public static readonly CancelIndicatorType Yes = new CancelIndicatorType("Yes", "Yes", "Y");

		private CancelIndicatorType(string key, string description, string dataloadFileCode)
		{
			Description = description;
			DataloadFileCode = dataloadFileCode;
			Add(dataloadFileCode, this);
			Add(key, this);
		}

		public string Description { get; }
		public string DataloadFileCode { get; }
	}
}