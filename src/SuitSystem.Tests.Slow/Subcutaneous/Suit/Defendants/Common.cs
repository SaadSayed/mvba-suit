using System;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Tests.Slow.Subcutaneous.Suit.Defendants
{
    public static class Common
    {
        public static Case CreateCase()
        {

            var @case = new Case();
            IoCUtility.GetInstance<IRepository>().Save(@case);
            return @case;
        }

        public static void SetRequiredFields(DefendantAngularModel defendantModel)
        {
            if (defendantModel.CaseId == 0)
            {
                var @case = CreateCase();
                defendantModel.CaseId = @case.Id;
            }

            defendantModel.Name = "John Doe "+Guid.NewGuid();
            defendantModel.HasMailingAddress = true;
            defendantModel.MailingAddress = new AngularUsAddressModel
            {
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new SemanticDropDownListModel
                {
                    SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
                },
                ZipCode = "78665",
                Country = new SemanticDropDownListModel
                {
                    SelectedValue = CountriesDropDownList.GetItem(Country.UnitedStates)
                }
            };
            var mediator = IoCUtility.GetInstance<IMediator>();
            var defendantType = SuitDefendantType.GetDefault();
            defendantModel.DefendantType = mediator.Send(new GetSuitDefendantTypesDropDownList.Request(defendantType)).Result;

        }
    }
}