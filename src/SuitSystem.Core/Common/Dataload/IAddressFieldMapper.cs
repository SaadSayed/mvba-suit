using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;

namespace SuitSystem.Core.Common.Dataload
{
	public interface IAddressFieldMapper
	{
		void Populate(DataloadAccountTaxRecord source, Address destination);
		string Key { get; }
	}
}