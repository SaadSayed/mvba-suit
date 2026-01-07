(function () {
    var displayDashBoard = function ($scope, queryService, flash, title, mapper, printService) {
        title.set('Dashboard');

        queryService.get($scope, '/DashBoard/Index').then(function(response) {
            $scope.item = response;
        });

        $scope.rebuildIndex = function () {
            $scope.response = null;
            queryService.get($scope, "/DashBoard/RebuildIndex").then(function (response) {
                $scope.response = $.extend(true, {}, response);
                flash.onEvent(response);
            });
        };

        $scope.exportSuits = function () {
            $scope.response = null;
            queryService.get($scope, "/DashBoard/ExportSuits").then(function (response) {
                $scope.response = $.extend(true, {}, response);
                flash.onEvent(response);
            });
        };

        $scope.forceExportBankruptcies = function () {
            $scope.response = null;
            queryService.get($scope, "/DashBoard/ForceExportBankruptcies").then(function (response) {
                $scope.response = $.extend(true, {}, response);
                flash.onEvent(response);
            });
        };

        $scope.exportBankruptcies = function () {
            $scope.response = null;
            queryService.get($scope, "/DashBoard/ExportBankruptcies").then(function (response) {
                $scope.response = $.extend(true, {}, response);
                flash.onEvent(response);
            });
        };

        $scope.exportSuitsWithEfilings = function () {
            $scope.response = null;
            queryService.get($scope, "/DashBoard/ExportSuitsWithEfilings").then(function (response) {
                $scope.response = $.extend(true, {}, response);
                flash.onEvent(response);
            });
        };

        $scope.backupLetterTemplates = function () {
            $scope.response = null;
            queryService.get($scope, "/DashBoard/BackupLetterTemplates").then(function (response) {
                flash.onEvent(response);
            });
        };

        $scope.restoreLetterTemplates = function () {
            $scope.response = null;
            queryService.get($scope, "/DashBoard/RestoreLetterTemplates").then(function (response) {
                flash.onEvent(response);
            });
        };

        $scope.backupJurisdictionMassMailDefaults = function () {
            $scope.response = null;
            queryService.get($scope, "/DashBoard/BackupJurisdictionMassMailDefaults").then(function (response) {
                flash.onEvent(response);
            });
        };

        $scope.restoreJurisdictionMassMailDefaults = function () {
            $scope.response = null;
            queryService.get($scope, "/DashBoard/RestoreJurisdictionMassMailDefaults").then(function (response) {
                flash.onEvent(response);
            });
        };

        $scope.exportWorkOrders = function () {
            queryService.get($scope, '/WorkOrders/Export').then(function (response) {
                flash.onEvent(response);
            });
        };
        $scope.importWorkOrders = function () {
            queryService.get($scope, '/WorkOrders/Import').then(function (response) {
                flash.onEvent(response);
            });
        };

        $scope.backupAccounts = function () {
            $scope.response = null;
            queryService.get($scope, "/DashBoard/BackupAccounts").then(function (response) {
                flash.onEvent(response);
            });
        };

        $scope.backupBatches = function () {
            $scope.response = null;
            queryService.get($scope, "/DashBoard/BackupBatches").then(function (response) {
                flash.onEvent(response);
            });
        };

        $scope.migrateRavenDbData = function () {
            $scope.response = null;
            queryService.get($scope, "/DashBoard/MigrateRavenDbData").then(function (response) {
                flash.onEvent(response);
            });
        };

        $scope.populateDataloadSummaryData = function () {
            $scope.response = null;
            queryService.get($scope, "/DashBoard/PopulateDataloadSummaryData").then(function (response) {
                flash.onEvent(response);
            });
        };

        $scope.repopulateEfileTexasCodes = function () {
            $scope.response = null;
            queryService.get($scope, "/DashBoard/RepopulateEfileTexasCodes").then(function (response) {
                flash.onEvent(response);
            });
        };

        $scope.updateRavenDbTaxes = function () {
            $scope.response = null;
            queryService.get($scope, "/DashBoard/UpdateRavenDbTaxes").then(function (response) {
                flash.onEvent(response);
            });
        };

        $scope.restoreBatches = function () {
            $scope.response = null;
            queryService.get($scope, "/DashBoard/RestoreBatches").then(function (response) {
                flash.onEvent(response);
            });
        };

        $scope.restoreAccounts = function () {
            $scope.response = null;
            queryService.get($scope, "/DashBoard/RestoreAccounts").then(function (response) {
                flash.onEvent(response);
            });
        };

        $scope.generateTestDataScripts = function () {
            queryService.get($scope, '/Dashboard/GenerateTestDataScripts').then(function(response) {
                flash.onEvent(response);
            });
        };

        $scope.disableEfiling = function () {
            queryService.get($scope, '/Dashboard/DisableEFiling').then(function(response) {
                $scope.item = response;
                flash.onEvent(response);
            });
        };

        $scope.enableEfiling = function () {
            queryService.get($scope, '/Dashboard/EnableEFiling').then(function (response) {
                $scope.item = response;
                flash.onEvent(response);
            });
        };

        $scope.downloadAccountsWithEarlyJudgmentsReport = function () {
            printService.downloadDocument($scope, '/DashBoard/GenerateEarlyJudgmentReport', '/DashBoard/DownloadEarlyJudgmentReport');
        };

        $scope.removeEarlyJudgmentsFromAccounts = function () {
            queryService.get($scope, '/Dashboard/RemoveEarlyJudgmentsFromAccounts').then(function (response) {
                $scope.item = response;
                flash.onEvent(response);
            });
        };
    };

    angular.module("iMPACT.Controllers")
        .controller("DashBoardCtrl", displayDashBoard);
})();