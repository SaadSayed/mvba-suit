using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Controllers.TractPropertyAccountControllerTests
{
    public static class Common
    {
        public static TractPropertyAccount CreateTractPropertyAccount(Tract tract, string accountNumber = "aaa")
        {
            var propertyAccount = new TractPropertyAccount
            {
                AccountNumber = accountNumber
            };
            tract.TractPropertyAccounts.Add(propertyAccount);
            propertyAccount.Tract = tract;
            Subcutaneous.Wrappers.Subcutaneous.Repository.Save(propertyAccount);
            return propertyAccount;
        }

        public static TaxRecordAngularModel CreateTaxRecord()
        {
            return new TaxRecordAngularModel
            {
                BaseTax = 10,
                SubjurisdictionId = TestObjects.AnySubjurisdiction.Id,
                TaxYear = 2022
            };
        }

    }
}