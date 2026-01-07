using System;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Tests.Slow.Subcutaneous.Suit.Intervenors
{
    public static class Common
    {
        public static void SetRequiredFields(SuitCasePartyModel model)
        {
            model.Name = "Larry";
        }

        public static Tuple<Party, string> CreateCaseAndIntervenor()
        {

            var @case = new Case();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.Save(@case);
            var caseIdentifier = @case.Id.ToString();

            var intervenor = new Party
            {
                Name = "Mary"
            };
            @case.Parties.Add(intervenor);
            intervenor.Case = @case;
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.Save(intervenor);
            return new Tuple<Party, string>(intervenor, caseIdentifier);
        }
    }
}