using System;

using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CommonDefendants_React
{
    public static class Common
    {
        public static void SetRequiredFields(CommonDefendantReactModel model)
        {
            if (model.Name.Length == 0)
            {
                model.Name = GetRandomName();
            }

            var capacities = SubcutaneousListsControllerWrapper.GetDefendantCapacities();
            model.Capacity = capacities[new Random().Next(capacities.Count)];
            var defendantTypes = SubcutaneousListsControllerWrapper.GetDefendantTypes();
            model.DefendantType = defendantTypes[new Random().Next(defendantTypes.Count)];

            model.Description = Guid.NewGuid() + " desc";

            var servicePartyTypes = SubcutaneousListsControllerWrapper.GetServicePartyTypes();
            var selectedServicePartyType = servicePartyTypes[new Random().Next(servicePartyTypes.Count)];
            var servicePartyType = ServicePartyType.GetFor(selectedServicePartyType.Identifier);
            model.ServicePartyType = new KeyAndDescriptionReactModel(servicePartyType);

            var serviceType = SubcutaneousListsControllerWrapper.GetServiceTypes();
            model.ServiceType = serviceType[new Random().Next(serviceType.Count)];
        }

        public static string GetRandomName()
        {
            var value = Guid.NewGuid().ToString();
            if (value.Length <= CommonDefendantMap.NameMaxLength)
            {
                return value;
            }

            return value.Substring(0, CommonDefendantMap.NameMaxLength);
        }
    }
}