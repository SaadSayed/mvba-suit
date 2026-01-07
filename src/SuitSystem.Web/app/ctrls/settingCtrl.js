(function () {
    var listSettings = function ($scope, $routeParams, queryService, flash, title, mapper, workingSetService) {

        $scope.pageUrl = "/Setting/List/";
        $scope.list = [];

        $scope.index = function() {
            var url = '/Setting/Index/';
            if (system.utilities.isNotUndefinedOrNullOrEmpty($routeParams.query)) {
                url = '/Setting/Query/' + $routeParams.query;
            }

            queryService.get($scope, url).then(function (response) {
                $scope.item = response.Filter;
                title.set('Settings');
                $scope.searchSettings();

                queryService.get($scope, '/WorkingSets/List').then(function(response) {
                    workingSetService.refreshWorkingSets(response);
                });
            });
        };

        $scope.index();

        $scope.searchSettings = function () {
            var data = {
                Filter: mapper.formatServerSentData($scope.item)
            };
            $scope.$broadcast("search", data);  // see $scope.$on("search" in page.js
        };

        $scope.resetFilters = function () {
            $scope.index();
        };

        $scope.sort = {
            column: "SettingDate",
            descending: true
        };

        $scope.sortList = function (data, after) {
            data.Filter = mapper.formatServerSentData($scope.item);
            $scope.$broadcast("search", data, // see $scope.$on("search" in page.js
                function () {
                    after();
            });
        };

        $scope.addToMyWorkingSets = function () {
            var data = {
                ItemIds: underscore.pluck(underscore.where($scope.list, { Selected: true}), 'Id')
            };

            queryService.post2($scope, '/Setting/AddSettingsToMyWorkingSets', data);
        };

        $scope.parseRequestDate = function (date) {
            return system.utilities.parseDate(date);
        };
    };

    var settingCases = function ($scope, $routeParams, editService, saveService, queryService, flash, title) {
        $scope.selectAllCases = false;
        $scope.anyCaseSelected = false;
        $scope.selectedCases = [];
        $scope.action = $routeParams.action;

        var url = '/Setting/ListCases/' + $routeParams.id + '/' + $routeParams.action;

        var pageTitle = 'Post Judgments';
        if ($scope.action === 'remove') {
            pageTitle = 'Remove Cases';
        }
        if ($scope.action === 'reverse') {
            pageTitle = 'Reverse Judgments';
        }
        if ($scope.action === 'reinstate') {
            pageTitle = 'Reinstate Cases';
        }

        editService.getItem($scope, url, pageTitle, function (response) {
            title.set(pageTitle + ' - ' + response.Name);
        });

        $scope.updateSelectedCases = function () {
            $scope.selectedCases = [];
            angular.forEach($scope.item.SettingCases, function (y) {
                if (y.Selected) {
                    $scope.selectedCases.push({
                        Id: y.Id,
                        Value: y.SettingStatus.Key
                    });
                }
            });
        };

        $scope.postJudgments = function () {
            $scope.updateSelectedCases();
            var data = {
                Id: $scope.item.Id,
                SettingDate: $scope.item.SettingDate,
                SettingCases: $scope.selectedCases
            };
            saveService.updateItemWithDataAndReload($scope, '/Setting/PostJudgments', data);
        };

        $scope.reverseJudgments = function () {
            $scope.updateSelectedCases();
            var data = {
                Id: $scope.item.Id,
                SettingCases: $scope.selectedCases
            };
            saveService.updateItemWithDataAndReload($scope, '/Setting/ReverseJudgments', data);
        };

        $scope.reinstateCasesInSetting = function () {
            $scope.updateSelectedCases();
            var data = {
                Id: $scope.item.Id,
                SettingDate: $scope.item.SettingDate,
                SettingCases: $scope.selectedCases
            };
            saveService.updateItemWithDataAndReload($scope, '/Setting/ReinstateCases', data);
        };

        $scope.removeCasesFromSetting = function () {
            $scope.updateSelectedCases();
            var data = {
                Id: $scope.item.Id,
                SettingCases: $scope.selectedCases,
                ReasonToRemoveCaseFromSetting: $scope.item.ReasonToRemoveCaseFromSetting.SelectedKey
            };
            saveService.updateItemWithDataAndReload($scope, '/Setting/RemoveCases', data);
        };
    };

    var settingSortCases = function ($scope, $routeParams, editService) {
        var url = '/Setting/EditSettingCases/' + $routeParams.id;
        $scope.sortUrl = "/Setting/SortCases";
        editService.getItem($scope, url, "Setting Cases", function () {
            $scope.itemId = $scope.item.Id;
            $scope.itemIds = [];
            angular.forEach($scope.item.Cases, function (x) {
                $scope.itemIds.push(x.SettingCaseId);
            });
        });
    };

    var editSetting = function ($scope, $routeParams, navigate, ajax, flash, editService, workingSetService, queryService, saveService, deleteService, documentSelectionService) {
        var url = '/Setting/Edit/' + $routeParams.id;
        $scope.action = 'edit';

        editService.getItem($scope, url, 'Edit Setting', function () {
            $scope.selectAll = true;
        });

        $scope.saveSetting = function () {
            saveService.updateItemAndReload($scope, '/Setting/Update');
        };

        $scope.selectSettingDocuments = function () {
            var selectedItems = [];
            angular.forEach($scope.item.SettingCases, function (item) {
                if (item.Selected && !item.IsDismissed) {
                    selectedItems.push(item.CaseId);
                }
            });
            documentSelectionService.selectDocuments($scope, selectedItems, 'settingDocuments/' + $scope.item.Id);
        };

        $scope.addToMyWorkingSets = function () {
            var data = {
                ItemIds: [$routeParams.id]
            };
            queryService.post2($scope, '/Setting/AddSettingsToMyWorkingSets', data, function (alert) {
                queryService.get($scope, '/WorkingSets/List').then(function (response) {
                    workingSetService.refreshWorkingSets(response);
                    flash.onRedirect(alert);
                    navigate.reload();
                });
            });
        };

        $scope.removeFromMyWorkingSets = function () {
            var data = {
                Id: $scope.item.WorkingSet.Id
            };
            queryService.post2($scope, '/WorkingSets/Remove', data, function (alert) {
                queryService.get($scope, '/WorkingSets/List').then(function (response) {
                    workingSetService.refreshWorkingSets(response);
                    flash.onRedirect(alert);
                    navigate.reload();
                });
            });
        };

        $scope.deleteSetting = function () {
            deleteService.deleteItem($scope, '/Setting/Delete', '/settings/');
        };
    };

    var updateSettingTaxes = function ($scope, $routeParams, editService, updateTaxService) {
        $scope.selectAll = false;
        $scope.workingSetType = 'setting';
        $scope.id = $routeParams.id;

        var url = '/Setting/ShowTaxes/' + $routeParams.id + '/' + $routeParams.workingSetId;
        editService.getItem($scope, url, 'Update Setting Taxes');

        $scope.checkAllWorkingSetTaxRecords = function () {
            $scope.selectAll = !$scope.selectAll;
        };

        $scope.updateTaxes = function() {
            updateTaxService.updateWorkingSetTaxes($scope);
        };
    };

    angular.module("iMPACT.Controllers")
        .controller("SettingsCtrl", listSettings)
        .controller("SettingCasesCtrl", settingCases)
        .controller("SettingSortCasesCtrl", settingSortCases)
        .controller("SettingEditCtrl", editSetting)
        .controller('SettingUpdateTaxesCtrl', updateSettingTaxes);
})();