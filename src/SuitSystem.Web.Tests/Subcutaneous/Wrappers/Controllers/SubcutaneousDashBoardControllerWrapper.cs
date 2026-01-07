using SuitSystem.Core;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousDashBoardControllerWrapper
    {

        public static DashboardModel Index()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, DashboardModel>(c => c.Index());
            result.VerifySuccess();
            return result;
        }

        public static Alert RebuildIndex()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, Alert>(c => c.RebuildIndex());
            result.VerifySuccess();
            return result;
        }

        public static Alert ExportSuits()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, Alert>(c => c.ExportSuits());
            result.VerifySuccess();
            return result;
        }

        public static Alert ExportZeroHashSuits()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, Alert>(c => c.ExportZeroHashSuits());
            result.VerifySuccess();
            return result;
        }

        public static Alert ForceExportBankruptcies()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, Alert>(c => c.ForceExportBankruptcies());
            result.VerifySuccess();
            return result;
        }

        public static Alert BackupLetterTemplates()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, Alert>(c => c.BackupLetterTemplates());
            result.VerifySuccess();
            return result;
        }

        public static Alert RestoreLetterTemplates()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, Alert>(c => c.RestoreLetterTemplates());
            result.VerifySuccess();
            return result;
        }

        public static Alert BackupJurisdictionMassMailDefaults()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, Alert>(c => c.BackupJurisdictionMassMailDefaults());
            result.VerifySuccess();
            return result;
        }

        public static Alert RestoreJurisdictionMassMailDefaults()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, Alert>(c => c.RestoreJurisdictionMassMailDefaults());
            result.VerifySuccess();
            return result;
        }
        
        public static Alert BackupBatches()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, Alert>(c => c.BackupBatches());
            result.VerifySuccess();
            return result;
        }

        public static Alert RestoreBatches()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, Alert>(c => c.RestoreBatches());
            result.VerifySuccess();
            return result;
        }

        public static Alert BackupAccounts()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, Alert>(c => c.BackupAccounts());
            result.VerifySuccess();
            return result;
        }

        public static Alert RestoreAccounts()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, Alert>(c => c.RestoreAccounts());
            result.VerifySuccess();
            return result;
        }

        public static Alert ExportBankruptcies()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, Alert>(c => c.ExportBankruptcies());
            result.VerifySuccess();
            return result;
        }

        public static Alert ExportSuitsWithEfilings()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, Alert>(c => c.ExportSuitsWithEfilings());
            result.VerifySuccess();
            return result;
        }

        public static SuitCaseSearchResultsModel DuplicateSuits()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, SuitCaseSearchResultsModel>(c => c.DuplicateSuits());
            result.VerifySuccess();
            return result;
        }

        public static SuitCaseSearchResultsModel SuitsMissingFilingCounty()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, SuitCaseSearchResultsModel>(c => c.SuitsMissingFilingCounty());
            result.VerifySuccess();
            return result;
        }

        public static Alert MigrateRavenDbData()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, Alert>(c => c.MigrateRavenDbData());
            result.VerifySuccess();
            return result;
        }

        public static Alert PopulateDataloadSummaryData()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, Alert>(c => c.PopulateDataloadSummaryData());
            result.VerifySuccess();
            return result;
        }

        public static Alert RepopulateEfileTexasCodes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, Alert>(c => c.RepopulateEfileTexasCodes());
            result.VerifySuccess();
            return result;
        }

        public static DashboardModel DisableEFiling()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, DashboardModel>(c => c.DisableEFiling());
            result.VerifySuccess();
            return result;
        }

        public static DashboardModel EnableEFiling()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, DashboardModel>(c => c.EnableEFiling());
            result.VerifySuccess();
            return result;
        }

        public static Alert UpdateRavenDbTaxes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, Alert>(c => c.UpdateRavenDbTaxes());
            result.VerifySuccess();
            return result;
        }

        public static ProcessMobileHomeLiensModel ProcessMobileHomeLiens()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, ProcessMobileHomeLiensModel>(c => c.ProcessMobileHomeLiens());
            result.VerifySuccess();
            return result;
        }

        public static AuditSuitsInSqlServerVsSuitsInRavenDbModel AuditSuitsInSqlServerVsSuitsInRavenDb()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, AuditSuitsInSqlServerVsSuitsInRavenDbModel>(c => c.AuditSuitsInSqlServerVsSuitsInRavenDb());
            result.VerifySuccess();
            return result;
        }

        public static Alert NewSuitAccountAudit()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, Alert>(c => c.NewSuitAccountAudit());
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateSuitAccountAuditReport()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, Alert>(c => c.GenerateSuitAccountAuditReport());
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateSuitAccountMissingTpaEpaIdAuditReport()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, Alert>(c => c.GenerateSuitAccountMissingTpaEpaIdAuditReport());
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateInsolventTaxRecordReport()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, Alert>(c => c.GenerateInsolventTaxRecordReport());
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateBankruptcyAccountMissingTpaEpaIdAuditReport()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, Alert>(c => c.GenerateBankruptcyAccountMissingTpaEpaIdAuditReport());
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateSuitJudgmentAccountAuditReport()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, Alert>(c => c.GenerateSuitJudgmentAccountAuditReport());
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateBankruptcyAccountAuditReport()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, Alert>(c => c.GenerateBankruptcyAccountAuditReport());
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateEarlyJudgmentReport()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, Alert>(c => c.GenerateEarlyJudgmentReport());
            result.VerifySuccess();
            return result;
        }

        public static RemoveEarlyJudgmentsFromAccountsResult RemoveEarlyJudgmentsFromAccounts()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, RemoveEarlyJudgmentsFromAccountsResult>(c => c.RemoveEarlyJudgmentsFromAccounts());
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateTestDataScripts()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DashBoardController, Alert>(c => c.GenerateTestDataScripts());
            result.VerifySuccess();
            return result;
        }
    }
}
