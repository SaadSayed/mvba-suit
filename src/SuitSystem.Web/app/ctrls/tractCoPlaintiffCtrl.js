(function () {
    var editTractCoPlaintiff = function ($scope, $routeParams, flash, navigate, ajax, editService, queryService, saveService, deleteService) {
        $scope.caseId = $routeParams.caseId;
        $scope.tractId = $routeParams.tractId;

        $scope.edit = false;
        $scope.addAmounts = false;

        $scope.editForm = function () {
            $scope.edit = true;
        };

        $scope.closeForm = function () {
            $scope.edit = false;
        };

        var url = '/TractCoPlaintiff/Edit/' + $routeParams.id;
        editService.getItem($scope, url, 'Edit Tract Co Plaintiff');

        $scope.confirmToDeleteAmount = function (amount) {
            if (amount.IsSubTotal) {
                $scope.deleteAmount(amount, '/TractCoPlaintiff/DeleteForYear');
            }
            else if (amount.IsTotal) {
                $scope.deleteAmount(amount, '/TractCoPlaintiff/DeleteAll');
            }
            else {
                $scope.deleteAmount(amount, '/TractCoPlaintiff/DeleteAmount');
            }
        };

        $scope.deleteAmount = function (amount, url) {
            var data = {
                Id: amount.Id,
                TractCoPlaintiffId: $scope.item.Id,
                Year: amount.Year
            };
            ajax.post(url, data)
                .success(function (response) {
                    if (flash.isError(response)) {
                        flash.onEvent(response);
                    } else if (flash.isSuccess(response)) {
                        var alert = response;
                        ajax.get('/TractCoPlaintiff/Edit/'+$scope.item.Id)
                            .success(function (response) {
                                $scope.item = response;
                                if (response.TractCoPlaintiffAmounts.length === 0) {
                                    $scope.edit = false;
                                }
                                flash.onEvent(alert);
                            });
                    }
                });
        };

        $scope.addCoPlaintiffAmounts = function () {
            var url = '/TractCoPlaintiff/AddAmounts';

            queryService.post($scope, url, $scope.item.Request).then(function (response) {
                flash.clear();
                if (!system.utilities.isUndefinedOrNull(response.Alert) && flash.isError(response.Alert)) {
                    flash.onEvent(response.Alert);
                    $scope.addAmounts = false;
                }
                else {
                    $scope.item.AddTractCoPlaintiffAmounts = response.Amounts;
                    $scope.addAmounts = true;
                }
            });
        };

        $scope.cancelAddAmounts = function () {
            $scope.addAmounts = false;
            $scope.item.Request.Year = null;
        };

        $scope.inValidYear = function() {
            if ($scope.item === undefined || $scope.item.Request === undefined) {
                return true;
            }
            var year = $scope.item.Request.Year;
            return system.utilities.isInValidYear(year);
        };

        $scope.getDeleteAmountConfirmationMessage = function(amount) {
            if (amount.IsSubTotal) {
                return 'Are you sure you want to delete all co-plaintiff amounts for the year ' + amount.Year + '?';
            }
            if (amount.IsTotal) {
                return 'Are you sure you want to delete all co-plaintiff amounts?';
            }
            return 'Are you sure you want to delete the co-plaintiff amount?';
        };

        $scope.getDeleteAmountButtonText = function(amount) {
            if (amount.IsSubTotal) {
                return amount.Year;
            }
            if (amount.IsTotal) {
                return 'Delete All';
            }
            return '';
        };

        $scope.updateTractCoPlaintiffAmounts = function () {
            queryService.post2($scope, '/TractCoPlaintiff/UpdateAmounts', $scope.item, function(response) {
                $scope.item.TractCoPlaintiffAmounts = response.TractCoPlaintiffAmounts;
            });
        };

        $scope.saveTractCoPlaintiff = function () {
            saveService.updateItemAndReload($scope, '/TractCoPlaintiff/Update');
        };

        $scope.deleteTractCoPlaintiff = function () {
            deleteService.deleteItem($scope, '/TractCoPlaintiff/Delete', '/tract/'+ $scope.caseId +'/'+ $scope.tractId + '/edit');
        };

        $scope.addNewTractCoPlaintiff = function() {
            if ($scope.item.HasJudgment) {
                flash.onEvent($scope.item.NoNewCoPlaintiffAlert);
            } else {
                navigate.to('tractCoPlaintiff/' + $scope.caseId + '/' + $scope.tractId + '/new');
            }
        };
    };

    var newTractCoPlaintiff = function ($scope, $routeParams, flash, navigate, editService, queryService, saveService) {
        $scope.caseId = $routeParams.caseId;
        $scope.tractId = $routeParams.tractId;

        var url = '/TractCoPlaintiff/New/' + $scope.tractId;
        editService.getItem($scope, url, 'New Tract Co-Plaintiff', function(response) {
            if (response.HasJudgment) {
                flash.onRedirect(response.NoNewCoPlaintiffAlert);
                navigate.to('tract/' + $scope.caseId + '/' + $scope.tractId + '/edit');
            }
        });

        $scope.saveTractCoPlaintiff = function () {
            saveService.createItem($scope, '/TractCoPlaintiff/Save', 'tractCoPlaintiff', function (response) {
                return '/tractCoPlaintiff/' + $scope.caseId + '/' + $scope.tractId + '/' + response.Id + '/edit';
            });
        };
    };

    angular.module('iMPACT.Controllers')
        .controller('TractCoPlaintiffEditCtrl', editTractCoPlaintiff)
        .controller('TractCoPlaintiffNewCtrl', newTractCoPlaintiff);
})();