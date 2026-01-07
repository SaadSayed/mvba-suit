using System;
using System.Linq;

namespace Builder.Tasks
{
    internal class DisplayYamlSettings : TaskHandler
    {
        public const string Name = ":display_settings";
        protected override string TextAfter { get; }
        public override string TaskName => Name;
        public override string[] Prerequisites => new string[] { };

        protected override void Handle()
        {
            foreach (var key in settings.Keys.Cast<string>().OrderBy(x => x).Where(x=>x.IndexOf("password", StringComparison.CurrentCultureIgnoreCase) == -1))
            {
                Console.WriteLine("\t" + key + "\t" + settings[key]);
            }
        }

        protected override string TextBefore { get; }
    }
}
