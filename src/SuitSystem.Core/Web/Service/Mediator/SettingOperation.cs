using MvbaCore;

namespace SuitSystem.Core.Web.Service.Mediator
{
    public class SettingOperation : NamedConstant<SettingOperation>
    {
        [DefaultKey]
        public static readonly SettingOperation PostJudgments = new SettingOperation("postjudgments", "Post Judgments", "post");
        public static readonly SettingOperation ReinstateCaseIntoSetting = new SettingOperation("reinstatecasesintosetting", "Reinstate Cases", "reinstate");
        public static readonly SettingOperation RemoveCaseFromSetting = new SettingOperation("removecasesfromsetting", "Remove Cases", "remove");
        public static readonly SettingOperation ReverseJudgments = new SettingOperation("reversejudgments", "Reverse Judgments", "reverse");

        private SettingOperation(string key, string description, string urlKey)
        {
            Description = description;
            UrlKey = urlKey;
            Add(key, this);
            Add(urlKey, this);
        }

        public string Description { get; }
        public string UrlKey { get; }
    }
}