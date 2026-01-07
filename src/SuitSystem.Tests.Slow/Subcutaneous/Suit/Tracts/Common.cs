using System;

using SuitSystem.Core.Domain;
using SuitSystem.Web.Controllers.Actions.Suit;

namespace SuitSystem.Tests.Slow.Subcutaneous.Suit.Tracts
{
    public static class Common
    {
        public static void SetRequiredFields(SuitCaseTractModel3 model)
        {
            model.AccountNumber = Guid.NewGuid().ToString();
        }

        public static Tuple<Tract, string> CreateCaseAndTract()
        {
            var @case = CreateCase();

            var tract = new Tract
            {
                AccountNumber = Guid.NewGuid().ToString()
            };

            @case.Tracts.Add(tract);
            tract.Case = @case;
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.Save(tract);
            return new Tuple<Tract, string>(tract, @case.Id.ToString());
        }

        public static Case CreateCase()
        {
            var @case = new Case();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.Save(@case);
            return @case;
        }
    }
}