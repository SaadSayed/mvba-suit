using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CommonDefendants_Angular
{
    public class Common
    {
        public static int CreateCommonDefendant()
        {
            var model = new CommonDefendantAngularModel
            {
                Capacity = new SemanticDropDownListModel
                {
                    SelectedValue = new DropDownListItemModel(Capacity.Lienholder.Key, "")
                },
                DefendantType = new SemanticDropDownListModel
                {
                    SelectedValue = new DropDownListItemModel(SuitDefendantType.Bank.Key, "")
                },
                Description = "Bob's Bank of Austin",
                Name = "Bob's bank",
                ServicePartyType = new SemanticDropDownListModel
                {
                    SelectedValue = new DropDownListItemModel(ServicePartyType.None.Key, "")
                },
                ServiceType = new SemanticDropDownListModel
                {
                    SelectedValue = new DropDownListItemModel(ServiceType.NoService.Key, "")
                }
            };

            var saveResult = SubcutaneousCommonDefendantsControllerWrapper.Save(model);
            return saveResult.Id;
        }
    }
}
