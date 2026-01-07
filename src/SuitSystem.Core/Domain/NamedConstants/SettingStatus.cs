using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class SettingStatus : NamedConstant<SettingStatus>
    {
        [DefaultKey]
        public static readonly SettingStatus PostJudgment = new SettingStatus("postjudgment", "Post Judgment");
        public static readonly SettingStatus WithdrawCaseFromSetting = new SettingStatus("withdrawcasefromsetting", "Withdraw");

        private SettingStatus(string key, string description)
        {
            Description = description;
            Add(key, this);
        }

        public string Description { get; }
    }
}