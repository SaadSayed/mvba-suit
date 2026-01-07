using System;
using System.Linq;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CoPlaintiffs
{
    public static class Common
    {
        public static void SetRequiredFields(CommonCoPlaintiffModel model)
        {
            if (model.Name.Length == 0)
            {
                model.Name = GetRandomName();
            }

            if (model.CoPlaintiffType.Identifier.Length == 0)
            {
                var dropDownListModel = SubcutaneousListsControllerWrapper.GetCoPlaintiffTypes();
                if (dropDownListModel.Values.Any())
                {
                    var listItem = dropDownListModel.Values.First();
                    model.CoPlaintiffType = listItem;
                }
                else
                {
                    var typeModel = SubcutaneousCoPlaintiffTypesControllerWrapper.New();
                    CoPlaintiffTypes_Angular.Common.SetRequiredFields(typeModel);
                    var result = SubcutaneousCoPlaintiffTypesControllerWrapper.Save(typeModel);
                    model.CoPlaintiffType = new ListItem(result.Id, null);
                }
            }

            if (string.IsNullOrEmpty(model.Address.Street))
            {
                model.Address = new ReactUsAddressModel
                {
                    CareOf = "Bob",
                    Street = "700 Jeffrey way",
                    City = "Round Rock",
                    State = new KeyAndDescriptionReactModel(State.Texas),
                    ZipCode = "78665",
                    ZipPlus = "1231"
                };
            }

            if (model.ScheduleDisplay.Key.Length == 0)
            {
                var options = SubcutaneousListsControllerWrapper.GetScheduleDisplayTypes();
                model.ScheduleDisplay = new KeyAndDescriptionReactModel(ScheduleDisplayType.GetFor(options.Values[new Random().Next(options.Values.Count)].Identifier));
            }

            model.JudgmentLanguage = "j lang";
            model.PetitionLanguage = "p lang";
        }

        public static string GetRandomName()
        {
            var value = Guid.NewGuid().ToString();
            if (value.Length <= CommonCoPlaintiffMap.NameMaxLength)
            {
                return value;
            }

            return value.Substring(0, CommonCoPlaintiffMap.NameMaxLength);
        }
    }
}