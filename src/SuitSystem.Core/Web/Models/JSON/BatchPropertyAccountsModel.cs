using System.Collections.Generic;

using MediatR;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class BatchPropertyAccountsModel : IHaveAlert
    {
        public string BatchId { get; set; }
        public List<string> EnterprisePropertyAccountIds { get; set; } = new List<string>();
        public DropDownListModel CalculationDate { get; set; } = new DropDownListModel();
        public DropDownListModel TaxCalculationMonth { get; set; }
        public int? TaxCalculationYear { get; set; }
        public string SuitType { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");

        public CalculationDate GetCalculationDate()
        {
            return IoCUtility.GetInstance<IMediator>().Send(new GetTaxCalculationDate.Request(GetMonthsDropDownList.TryGetSelectedMonth(TaxCalculationMonth)?.MonthNumber, TaxCalculationYear, CalculationDate?.SelectedValue?.Key)).Result;
        }
    }
}