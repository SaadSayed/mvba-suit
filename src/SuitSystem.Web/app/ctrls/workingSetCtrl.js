(function () {
    var listWorkingSets = function ($scope, $rootScope, title, workingSetService, flash, queryService, listService, ajax, navigate) {
        title.set('My Working Sets');

        $scope.searchFilter = function (workingSet) {
            return listService.searchItem($scope, workingSet);
        };

        listService.getItems($scope, '/WorkingSets/List', 'My Working Sets', function(response) {
            $scope.items = response.Items;
            $scope.itemIds = system.sortable.getItemIds($scope.items);
            $scope.ShareWorkingSetsWithUser = response.ShareWorkingSetsWithUser;
            $scope.assignList = true;
        });

        $scope.removeFromMyWorkingSets = function () {
            var data = {
                ItemIds: []
            };
            $scope.filteredItems.filter(function (item) {
                if (item.Selected) {
                    data.ItemIds.push(item.Id);
                }
            });


            ajax.post('/WorkingSets/RemoveMultiple', data)
                .success(function (alert) {
                    queryService.get($scope, '/WorkingSets/List').then(function(response) {
                        workingSetService.refreshWorkingSets(response);
                        flash.onRedirect(alert);
                        navigate.reload();
                    });
                });
        };

        $scope.updateMyWorkingSets = function() {
          queryService.get($scope, '/WorkingSets/List').then(function(response) {
              workingSetService.refreshWorkingSets(response);
          });
        };

        $scope.getWorkingSetUrl = function(workingSet) {
            return workingSetService.getWorkingSetUrl(workingSet);
        };

        $scope.sortUrl = "/WorkingSets/Sort";

        $scope.$watch('WorkingSet', function () {
            if ($rootScope.WorkingSet !== undefined && $rootScope.WorkingSet.AllWorkingSets !== undefined && $scope.items !== undefined) {
                navigate.reload();
            }
        });
    };

    var sortWorkingSetCases = function ($scope, $routeParams, editService, workingSetService) {
        $scope.entity = 'workingSet';
        $scope.entityDisplay = 'Working Set';

        var url = '/CaseSet/Edit/' + $routeParams.id;
        var title = 'Working Set Cases';
        $scope.sortUrl = "/WorkingSets/SortCases";

        editService.getItem($scope, url, title, function (response) {
            $scope.itemId = $scope.item.WorkingSet.Id;
            $scope.itemIds = system.sortable.getItemIds(response.Cases);
        });

        $scope.removeCasesFromWorkingSet = function () {
            workingSetService.removeCasesFromWorkingSet($scope, $scope.item.WorkingSet.Id, '/WorkingSets/RemoveCases', url, title);
        };
    };

    var editWorkingSet = function ($scope, $routeParams, documentSelectionService, editService, saveService, workingSetService, queryService, flash, mapper, caseSearchService, printService) {
        var url = '/CaseSet/Edit/' + $routeParams.id;
        var title = 'Edit Working Set';
        $scope.action = 'edit';

        $scope.editWorkingSet = function () {
            $scope.edit = true;
        };

        $scope.cancel = function () {
            queryService.get($scope, url).then(function (response) {
                $scope.item.Name = response.Name;
            });
            $scope.edit = false;
        };

        editService.getItem($scope, url, title, function() {
            angular.forEach($scope.item.Cases, function (x) {
                x.Selected = true;
            });
            $scope.ShareWorkingSetsWithUser = $scope.item.ShareWorkingSetsWithUser;
            $scope.assignList = false;
            $scope.selectAll = true;
        });

        $scope.saveWorkingSet = function () {
            saveService.updateItem($scope, '/CaseSet/Update', function () {
                $scope.edit = false;
            });
        };

        $scope.removeFromMyWorkingSets = function () {
            workingSetService.removeFromMyWorkingSets($scope);
        };

        $scope.selectCaseSetDocuments = function () {
            var selectedItems = [];
            angular.forEach($scope.item.Cases, function (item) {
                if (item.Selected) {
                    selectedItems.push(item.Id);
                }
            });
            documentSelectionService.selectDocuments($scope, selectedItems, 'caseSetDocuments/'+ $scope.item.Id + '/'+ $routeParams.id);
        };

        $scope.exportSelectedCasesToRavenDb = function () {
            var selectedItems = [];
            angular.forEach($scope.item.Cases, function (item) {
                if (item.Selected) {
                    selectedItems.push(item.Id);
                }
            });
            var data =
            {
                CaseIds: selectedItems
            };

            queryService.post($scope, '/WorkingSets/ExportSelectedCasesToRavenDb', data).then(function (response) {
                flash.onEvent(response);
            });
        };

        $scope.generateLisPendens = function() {
            var selectedItems = [];
            angular.forEach($scope.item.Cases, function (item) {
                if (item.Selected) {
                    selectedItems.push(item.Id);
                }
            });
            documentSelectionService.selectReleaseOfLisPendens($scope, selectedItems, $routeParams.id, 'generateLisPendensForCaseSet/'+ $scope.item.Id + '/'+ $routeParams.id);
        };

        $scope.removeCasesFromWorkingSet = function () {
            workingSetService.removeCasesFromWorkingSet($scope, $scope.item.WorkingSet.Id, '/WorkingSets/RemoveCases', url, title);
        };

        $scope.generateAndDownloadSelectedExportCasesToWord = function () {
            var data = mapper.formatServerSentData($scope.item);
            data.Cases = caseSearchService.getCheckedCases($scope).Cases;
            printService.printItem($scope, '/Search/GenerateSelectedCasesSearchWordFile', '/Search/DownloadAdvancedCaseSearchWordFile', data);
        };

        $scope.generateAndDownloadToWord = function () {
            var data = {
                Cases: [],
                IncludeAccountNumbers: true
            };
            angular.forEach($scope.item.Cases,
                function (item) {
                    data.Cases.push(item.Id);
                });
            printService.printItem($scope, '/Search/GenerateSelectedCasesSearchWordFile', '/Search/DownloadAdvancedCaseSearchWordFile', data);
        };

        $scope.generateAndDownloadSelectedToWord = function () {
            var data = {
                Cases: [],
                IncludeAccountNumbers: true
            };
            angular.forEach($scope.item.Cases,
                function (item) {
                    if (item.Selected) {
                        data.Cases.push(item.Id);
                    }
                });
            printService.printItem($scope, '/Search/GenerateSelectedCasesSearchWordFile', '/Search/DownloadAdvancedCaseSearchWordFile', data);
        };

        $scope.generateAndDownloadToCsv = function () {
            var data = {
                Cases: [],
                IncludeAccountNumbers: true
            };
            angular.forEach($scope.item.Cases,
                function (item) {
                    data.Cases.push(item.Id);
                });
            printService.printItem($scope, '/Search/GenerateSelectedCasesSearchLinePerCaseCsvFile', '/Search/DownloadAdvancedCaseSearchLinePerCaseCsvFile', data);
        };

        $scope.generateAndDownloadSelectedToCsv = function () {
            var data = {
                Cases: [],
                IncludeAccountNumbers: true
            };
            angular.forEach($scope.item.Cases,
                function (item) {
                    if (item.Selected) {
                        data.Cases.push(item.Id);
                    }
                });
            printService.printItem($scope, '/Search/GenerateSelectedCasesSearchLinePerCaseCsvFile', '/Search/DownloadAdvancedCaseSearchLinePerCaseCsvFile', data);
        };

        $scope.generateAndDownloadLinePerAccountToCsv = function () {
            var data = {
                Cases: [],
                IncludeAccountNumbers: true
            };
            angular.forEach($scope.item.Cases,
                function (item) {
                    data.Cases.push(item.Id);
                });
            printService.printItem($scope, '/Search/GenerateSelectedCasesSearchLinePerAccountCsvFile', '/Search/DownloadAdvancedCaseSearchLinePerAccountCsvFile', data);
        };

        $scope.generateAndDownloadSelectedLinePerAccountToCsv = function () {
            var data = {
                Cases: [],
                IncludeAccountNumbers: true
            };
            angular.forEach($scope.item.Cases,
                function (item) {
                    if (item.Selected) {
                        data.Cases.push(item.Id);
                    }
                });

            printService.printItem($scope, '/Search/GenerateSelectedCasesSearchLinePerAccountCsvFile', '/Search/DownloadAdvancedCaseSearchLinePerAccountCsvFile', data);
        };
    };

    var updateWorkingSetTaxes = function ($scope, $routeParams, editService, updateTaxService) {
        $scope.selectAll = false;
        $scope.workingSetType = 'workingSet';
        $scope.id = $routeParams.id;
        
        var url = '/CaseSet/ShowTaxes/' + $routeParams.id;
        editService.getItem($scope, url, 'Update Working Set Taxes');

        $scope.checkAllWorkingSetTaxRecords = function () {
            $scope.selectAll = !$scope.selectAll;
        };

        $scope.updateTaxes = function() {
            updateTaxService.updateWorkingSetTaxes($scope);
        };
    };

    angular.module('iMPACT.Controllers')
        .controller('WorkingSetsCtrl', listWorkingSets)
        .controller('WorkingSetEditCtrl', editWorkingSet)
        .controller('WorkingSetSortCtrl', sortWorkingSetCases)
        .controller('WorkingSetUpdateTaxesCtrl', updateWorkingSetTaxes);
})();