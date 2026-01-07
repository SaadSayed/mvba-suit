namespace Builder.Domain
{
    internal class ConfigFileSettings
    {
        public string web { get; set; }
        public string processor { get; set; }
        public string web_ui_tests { get; set; }
        public string ui_other_tests { get; set; }
        public string web_ui_efiling_tests { get; set; }
        public string database_rebuild { get; set; }
        public string database_update { get; set; }
        public string tests { get; set; }
        public string qunit_tests { get; set; }
        public string web_tests { get; set; }
        public string dataload_tests { get; set; }
    }
}