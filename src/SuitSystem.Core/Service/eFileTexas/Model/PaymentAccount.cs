using System;

using TexasCourtFiling.Domain.eFileTexas;

namespace SuitSystem.Core.Service.eFileTexas.Model
{
    [Serializable]
    public class PaymentAccount : IPaymentAccount
    {
        public string ChargeReason { get; set; }
        public string Guid { get; set; }
    }
}