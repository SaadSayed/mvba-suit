(function () {
    var appCtrl = function ($rootScope, $scope, ajax) {
        var url = '/UserAuthorization/Authorize';
        ajax.get(url).success(function (response) {
            $scope.LoginName = response.LoginName;
            $scope.IsTestServer = response.IsTestServer;
            $scope.MinifyFiles = response.MinifyFiles;
            $rootScope.Permission = response.Permission;

            // alphabetical please
            $rootScope.CanChangeBankruptcies = response.Permission.ToChangeBankruptcies;
            $rootScope.CanChangeFilingStatus = response.Permission.ToChangeFilingStatus;
            $rootScope.CanChangeLitigation = response.Permission.ToChangeLitigation;
            $rootScope.CanChangeLookupData = response.Permission.ToChangeLookupData;
            $rootScope.CanChangeBankruptcyLookupData = response.Permission.ToChangeBankruptcyLookupData;
            $rootScope.CanChangeOthersComments = response.Permission.ToChangeOthersComments;
            $rootScope.CanDeactivateCase = response.Permission.ToDeactivateCase;
            $rootScope.CanDeleteUploadedFiles = response.Permission.ToDeleteUploadedFiles;
            $rootScope.CanEFile = response.Permission.ToEFile;
            $rootScope.CanEditAccountTaxes = response.Permission.ToEditAccountTaxes;
            $rootScope.CanImportHolds = response.Permission.ToImportHolds;
            $rootScope.CanManageDataloads = response.Permission.ToManageDataloads;
            $rootScope.CanRequestMassMail = response.Permission.ToRequestMassMail;
            $rootScope.CanSaveTeaData = response.Permission.ToSaveTeaData;
            $rootScope.CanSeeOthersEFilingsInTheMasterList = response.Permission.ToSeeOthersEFilingsInTheMasterList;
            $rootScope.CanSendLastAction = response.Permission.ToSendLastAction;
            $rootScope.CanUploadStampedDocuments = response.Permission.ToUploadStampedDocuments;
            $rootScope.CanViewLitigation = response.Permission.ToViewLitigation;

            $rootScope.IsAdmin = response.Permission.IsAdmin;
            $scope.build = window.impactVersion;
            $scope.copyright = "2008-" + new Date().getFullYear();
            $scope.company = "McCreary, Veselka, Bragg & Allen, P.C.";
        });
    };
    angular.module('iMPACT.Controllers')
        .controller('AppCtrl', appCtrl);
})();