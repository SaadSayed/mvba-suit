(function () {
    var displayMenu = function ($scope, $rootScope, queryService, flash, batchService, workingSetService, navigate) {
        $scope.showMenu = false;
        $scope.suitType = 'suit';
        var url = '/Menu/ShowMenu';

        queryService.get($scope, url).then(function (response) {
            $scope.item = response;
            $scope.showMenu = true;
            var pageSize = localStorage.getItem('pageSize');
            if (system.utilities.isNotUndefinedOrNullOrEmpty(pageSize)) {
                $scope.item.PageSize.SelectedValue = { Id: parseInt(pageSize), Value: pageSize };
            }
            batchService.refreshBatches(response.BatchList);
            workingSetService.refreshWorkingSets(response.WorkingSetList);
        });

        $scope.setDefaultPagerType = function (pagerType) {
            var currentPagerType = localStorage.getItem('defaultPagerType');
            $rootScope.DefaultPagerType = pagerType;
            localStorage.setItem('defaultPagerType', pagerType);
            if (currentPagerType !== pagerType) {
                $rootScope.$broadcast('pagerTypeChanged', pagerType);
            }
        };

        $scope.mapPermissions = function(response) {
            $rootScope.Permission = response;

            // alphabetical please
            $rootScope.CanChangeBankruptcies = response.ToChangeBankruptcies;
            $rootScope.CanChangeFilingStatus = response.ToChangeFilingStatus;
            $rootScope.CanChangeLitigation = response.ToChangeLitigation;
            $rootScope.CanChangeLookupData = response.ToChangeLookupData;
            $rootScope.CanChangeBankruptcyLookupData = response.ToChangeBankruptcyLookupData;
            $rootScope.CanChangeOthersComments = response.ToChangeOthersComments;
            $rootScope.CanDeactivateCase = response.ToDeactivateCase;
            $rootScope.CanDeleteUploadedFiles = response.ToDeleteUploadedFiles;
            $rootScope.CanEFile = response.ToEFile;
            $rootScope.CanEditAccountTaxes = response.ToEditAccountTaxes;
            $rootScope.CanImportHolds = response.ToImportHolds;
            $rootScope.CanManageDataloads = response.ToManageDataloads;
            $rootScope.CanRequestMassMail = response.ToRequestMassMail;
            $rootScope.CanSaveTeaData = response.ToSaveTeaData;
            $rootScope.CanSeeOthersEFilingsInTheMasterList = response.ToSeeOthersEFilingsInTheMasterList;
            $rootScope.CanSendLastAction = response.ToSendLastAction;
            $rootScope.CanViewLitigation = response.ToViewLitigation;

            $rootScope.IsAdmin = response.IsAdmin;
        };

        $scope.changePermission = function (permissionName) {
            var data = {
                PermissionName: permissionName
            };
            queryService.post2($scope, '/Users/ChangeUserImpersonatedPermission', data, function (response) {
                $scope.mapPermissions(response);
                navigate.reload();
            });
        };

        $scope.resetPermissions = function () {
            queryService.post2($scope, '/Users/ResetUserImpersonatedPermissions', null, function (response) {
                $scope.mapPermissions(response);

                navigate.reload();
            });
        };

        $scope.removeAllPermissions = function () {
            queryService.post2($scope, '/Users/RemoveAllUserImpersonatablePermissions', null, function (response) {
                $scope.mapPermissions(response);

                navigate.reload();
            });
        };

        $scope.getWorkingSetUrl = function(workingSet) {
            return workingSetService.getWorkingSetUrl(workingSet);
        };

        var defaultPagerType = localStorage.getItem('defaultPagerType');
        defaultPagerType = (defaultPagerType === null || defaultPagerType === undefined) ? 'page' : defaultPagerType;
        $scope.setDefaultPagerType(defaultPagerType);

        var hasErrors = false;
        $scope.$on('errors-on-submit', function () {
            hasErrors = true;
        });

        $scope.setPageSize = function () {
            var pageSize = $scope.item.PageSize.SelectedValue.Id;
            localStorage.setItem('pageSize', pageSize);
            $rootScope.pageSize = pageSize;
            flash.onEvent({
                Type: 'success',
                Text: 'Page Size is set to '+pageSize
            });
            $scope.$broadcast('pageSizeChanged');
            system.utilities.closeModal("setPageSizeModal");
        };

        $scope.createCase = function() {
            navigate.toUrl('case/' + $scope.item.SuitType.SelectedKey +'/new');
            system.utilities.closeModal('selectMenuSuitType');
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('MenuCtrl', displayMenu);
})();