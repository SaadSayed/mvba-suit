using System;
using System.Collections.Generic;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Tests.Slow.Subcutaneous.Suit.Answers
{
    public static class Common
    {
        public static void SetRequiredFields(AnswerModel model, Defendant defendant)
        {
            model.Attorney = new AttorneyAngularModel
            {
                Name = "Bob"
            };
            model.AnswerDefendants = new List<KeyValue>
            {
                new KeyValue(defendant.Id, "", true)
            };
        }

        public static Tuple<Defendant, string> CreateCaseAndDefendant()
        {

            var @case = Web.Tests.Controllers.DefendantsControllerTests.Common.CreateCase();
            var caseIdentifier = @case.Id.ToString();

            var defendant = Web.Tests.Controllers.DefendantsControllerTests.Common.CreateDefendant(@case);
            return new Tuple<Defendant, string>(defendant, caseIdentifier);
        }
    }
}