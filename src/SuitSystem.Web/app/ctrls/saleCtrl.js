(function () {
    var listSales = function ($scope, $routeParams, queryService, workingSetService, flash, title, mapper) {

        $scope.pageUrl = "/Sale/List/";
        $scope.list = [];

        $scope.index = function() {
            var url = '/Sale/Index/';
            if (system.utilities.isNotUndefinedOrNullOrEmpty($routeParams.query)) {
                url = '/Sale/Query/' + $routeParams.query;
            }

            queryService.get($scope, url).then(function (response) {
                $scope.item = response.Filter;
                title.set('Sales');
                $scope.searchSales();

                queryService.get($scope, '/WorkingSets/List').then(function (response) {
                    workingSetService.refreshWorkingSets(response);
                });
            });
        };

        $scope.index();

        $scope.searchSales = function () {
            var data = {
                Filter: mapper.formatServerSentData($scope.item)
            };
            $scope.$broadcast("search", data);  // see $scope.$on("search" in page.js
        };

        $scope.resetFilters = function () {
            $scope.index();
        };

        $scope.sort = {
            column: "SaleDate",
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
                ItemIds: underscore.pluck(underscore.where($scope.list, {Selected: true}), 'Id')
            };

            queryService.post2($scope, '/Sale/AddSalesToMyWorkingSets', data);
        };

        $scope.parseRequestDate = function (date) {
            return system.utilities.parseDate(date);
        };
    };

    var saleCases = function ($scope, $routeParams, editService, workingSetService) {
        $scope.selectAllTracts = false;
        $scope.anyTractSelected = false;
        $scope.selectedTracts = [];
        $scope.entity = 'sale';
        $scope.entityDisplay = 'Sale';

        var url = '/Sale/ListCases/' + $routeParams.id;
        var title = 'Sale Cases';
        $scope.sortUrl = "/Sale/SortCases";

        editService.getItem($scope, url, title, function (response) {
            $scope.itemId = $scope.item.Id;
            $scope.itemIds = system.sortable.getItemIds(response.Cases);
        });

        $scope.removeCasesFromWorkingSet = function () {
            workingSetService.removeCasesFromWorkingSet($scope, $scope.item.Id, '/Sale/RemoveCases', url, title);
        };
    };

    var saleTracts = function ($scope, $routeParams, editService, saveService, title) {
        $scope.selectAllTracts = false;
        $scope.anyTractSelected = false;
        $scope.selectedTracts = [];
        $scope.action = $routeParams.action;

        var url = '/Sale/ListTracts/' + $routeParams.id + '/' + $routeParams.action;

        var pageTitle = 'Add tracts to sale';
        if ($scope.action === 'remove') {
            pageTitle = 'Remove tracts from sale';
        }
        if ($scope.action === 'reactivate') {
            pageTitle = 'Reactivate tracts in sale';
        }

        editService.getItem($scope, url, pageTitle, function (response) {
            title.set(pageTitle + ' - ' + response.Name);
        });

        $scope.updateSelectedTracts = function () {
            $scope.anyTractSelected = $scope.selectAllTracts;
            $scope.selectedTracts = [];
            angular.forEach($scope.item.SaleCases, function (x) {
                angular.forEach(x.SaleTracts,
                    function (y) {
                        if (!y.DisableSelection && y.Status === "salepending") {
                            y.Selected = $scope.selectAllTracts;
                            if (y.Selected) {
                                $scope.selectedTracts.push(y.Id);
                            }
                        }
                    });
            });
        };

        $scope.checkIfAllTractsSelected = function () {
            var all = true;
            var any = false;
            $scope.selectedTracts = [];
            angular.forEach($scope.item.SaleCases, function (x) {
                angular.forEach(x.SaleTracts,
                    function (y) {
                        if (!y.DisableSelection && y.Status === "salepending") {
                            all = all && y.Selected;
                            if (y.Selected) {
                                $scope.selectedTracts.push(y.Id);
                                any = true;
                            }
                        }
                    });
            });
            $scope.selectAllTracts = all;
            $scope.anyTractSelected = any;
        };

        $scope.addTractsToSale = function () {
            var data = {
                Id: $scope.item.Id,
                ItemIds: $scope.selectedTracts
            };

            saveService.updateItemWithDataAndReload($scope, '/Sale/AddTracts', data);
        };

        $scope.reactivateTractsInSale = function () {
            var data = {
                Id: $scope.item.Id,
                ItemIds: $scope.selectedTracts
            };
            saveService.updateItemWithDataAndReload($scope, '/Sale/ReactivateTracts', data);
        };
    };

    var editSaleTract = function ($scope, $routeParams, editService, saveService) {
        var url = '/Sale/EditSaleTract/' + $routeParams.id;
        editService.getItem($scope, url, 'Edit Sale Tract');

        $scope.reactivateTractInSale = function () {
            var data = {
                Id: $scope.item.Id
            };
            saveService.updateItemWithDataAndReload($scope, '/Sale/ReactivateTract', data);
        };

        $scope.updateSaleTract = function () {
            saveService.updateItem($scope, '/Sale/UpdateSaleTract', function () {
                $scope.item.IsWithdrawn = $scope.item.Status.SelectedValue.Key === 'withdrawn';
            });
        };
    };

    var editSale = function ($scope, $routeParams, navigate, flash, editService, workingSetService, queryService, saveService, deleteService, documentSelectionService) {
        var url = '/Sale/Edit/' + $routeParams.id;
        $scope.action = 'edit';

        editService.getItem($scope, url, 'Edit Sale', function () {
            $scope.selectAll = true;
        });

        $scope.saveSale = function () {
            saveService.updateItem($scope, '/Sale/Update');
        };

        $scope.updateDeputyOfficer = function () {
            if (system.utilities.isUndefinedOrNullOrEmpty($scope.item.SaleOfficer.SelectedValue) || $scope.item.SaleOfficer.SelectedValue.Id === 0) {
                $scope.item.DeputySaleOfficer = '';
            } else {
                queryService.get($scope, '/Sale/GetDeputy/' + $scope.item.SaleOfficer.SelectedValue.Id).then(function (response) {
                    $scope.item.DeputySaleOfficer = response.Name;
                });
            }
        };

        $scope.selectSaleDocuments = function () {
            var selectedItems = [];
            angular.forEach($scope.item.SaleCases, function (item) {
                if (item.Selected) {
                    selectedItems.push(item.Id);
                }
            });
            documentSelectionService.selectDocuments($scope, selectedItems, 'saleDocuments/' + $scope.item.Id);
        };

        $scope.addToMyWorkingSets = function () {
            var data = {
                ItemIds: [$routeParams.id]
            };
            queryService.post2($scope, '/Sale/AddSalesToMyWorkingSets', data, function (alert) {
                queryService.get($scope, '/WorkingSets/List').then(function (response) {
                    workingSetService.refreshWorkingSets(response);
                    flash.onRedirect(alert);
                    navigate.reload();
                });
            });
        };

        $scope.removeFromMyWorkingSets = function () {
            workingSetService.removeFromMyWorkingSets($scope);
        };

        $scope.deleteSale = function () {
            deleteService.deleteItem($scope, '/Sale/Delete', '/sales/');
        };
    };
    angular.module("iMPACT.Controllers")
        .controller("SalesCtrl", listSales)
        .controller("SaleTractsCtrl", saleTracts)
        .controller("SaleCasesCtrl", saleCases)
        .controller("SaleTractEditCtrl", editSaleTract)
        .controller("SaleEditCtrl", editSale);
})();