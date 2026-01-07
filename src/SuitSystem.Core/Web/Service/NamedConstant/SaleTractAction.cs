using MvbaCore;

namespace SuitSystem.Core.Web.Service.NamedConstant
{
    public class SaleTractAction : NamedConstant<SaleTractAction>
    {
        public static readonly SaleTractAction AddAction = new SaleTractAction("add");
        public static readonly SaleTractAction RemoveAction = new SaleTractAction("remove");
        public static readonly SaleTractAction ReactivateAction = new SaleTractAction("reactivate");

        private SaleTractAction(string key)
        {
            Add(key, this);
        }
    }
}