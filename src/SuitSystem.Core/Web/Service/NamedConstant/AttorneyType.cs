using MvbaCore;

namespace SuitSystem.Core.Web.Service.NamedConstant
{
    public class AttorneyType : NamedConstant<AttorneyType>
    {
        public static readonly AttorneyType AdLitem = new AttorneyType("adlitem", "AdLitem");
        public static readonly AttorneyType Defendant = new AttorneyType("defendant", "Defendant");
        public static readonly AttorneyType Interested = new AttorneyType("interested", "Interested");
        public static readonly AttorneyType NonMvba = new AttorneyType("nonmvba", "NonMvba");
        public static readonly AttorneyType Signing = new AttorneyType("signing", "Signing");
        public static readonly AttorneyType ServiceOnly = new AttorneyType("service", "Service-Only");

        private AttorneyType(string description, string key)
        {
            Description = description;
            Add(key, this);
        }

        public string Description { get; }
    }
}