using MvbaCore;

namespace SuitSystem.Core.Web.Service.NamedConstant
{
    public class TaxUpdateStatus : NamedConstant<TaxUpdateStatus>
    {
        public static readonly TaxUpdateStatus AddedFromEnterprise = new TaxUpdateStatus("AddedFromEnterprise");
        public static readonly TaxUpdateStatus ChangedInEnterprise = new TaxUpdateStatus("ChangedInEnterprise");
        [DefaultKey]
        public static readonly TaxUpdateStatus NoChange = new TaxUpdateStatus("NoChange");
        public static readonly TaxUpdateStatus RemovedFromEnterprise = new TaxUpdateStatus("RemovedFromEnterprise");

        private TaxUpdateStatus(string key)
        {
            Add(key, this);
        }
    }
}