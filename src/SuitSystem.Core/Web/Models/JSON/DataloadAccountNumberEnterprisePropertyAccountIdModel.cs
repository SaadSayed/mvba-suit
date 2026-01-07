using System;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DataloadAccountNumberEnterprisePropertyAccountIdModel : IEquatable<DataloadAccountNumberEnterprisePropertyAccountIdModel>
    {
        [System.Diagnostics.DebuggerStepThrough]
        public DataloadAccountNumberEnterprisePropertyAccountIdModel(string accountNumber, string enterprisePropertyAccountId)
        {
            AccountNumber = accountNumber;
            EnterprisePropertyAccountId = enterprisePropertyAccountId;
        }

        public string AccountNumber { get; set; }
        public string EnterprisePropertyAccountId { get; set; }

        public bool Equals(DataloadAccountNumberEnterprisePropertyAccountIdModel other)
        {
            if (other is null)
            {
                return false;
            }

            if (ReferenceEquals(this, other))
            {
                return true;
            }

            return string.Equals(AccountNumber, other.AccountNumber) && string.Equals(EnterprisePropertyAccountId, other.EnterprisePropertyAccountId);
        }

        public override bool Equals(object obj)
        {
            if (obj is null)
            {
                return false;
            }

            if (ReferenceEquals(this, obj))
            {
                return true;
            }

            if (obj.GetType() != GetType())
            {
                return false;
            }

            return Equals((DataloadAccountNumberEnterprisePropertyAccountIdModel)obj);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(AccountNumber, EnterprisePropertyAccountId);
        }
    }
}