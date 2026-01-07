using System;

using TexasCourtFiling.Domain.eFileTexas;

namespace SuitSystem.Core.Service.eFileTexas.Model
{
    [Serializable]
    public class Payment : IPayment
    {
        public IPaymentAccount Account { get; set; }
        public string ChargeReason { get; set; }
        public decimal Amount { get; set; }
    }
}