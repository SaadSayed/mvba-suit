angular.module('directives.iMPACT')
    .controller('addBatchCtrl', function ($scope, $rootScope, flash, batchService, queryService) {
        $scope.createBatch = function () {
            queryService.postWithValidation($scope, '/Batches/Create', $scope.newBatch, function (response) {
                flash.onEvent(response.Alert);
                $scope.newBatch.Name = null;
                $scope.newBatch.Description = null;
                batchService.refreshBatches(response);
                system.utilities.closeModal("addBatchModal");
            });
        };

        $scope.changeDefaultBatch = function () {
            var batch = {
                DefaultBatchId: $scope.defaultBatch.SelectedKey
            };
            queryService.postWithValidation($scope, '/Batches/SetDefaultBatch', batch, function (response) {
                flash.onEvent(response.Alert);
                batchService.refreshBatches(response);
                system.utilities.closeModal("changeDefaultBatchModal");
            });
        };
    })
    .directive('addBatch', function ($rootScope) {
        return {
            restrict: 'EA',
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/addBatch.tpl.html?' + window.impactVersion;
            },
            controller: 'addBatchCtrl',
            link: function (scope) {
                angular.element('#addBatchModal').on('show.bs.modal', function () {
                    scope.newBatch = $rootScope.Batch.AddBatch;
                });
                angular.element('#changeDefaultBatchModal').on('show.bs.modal', function () {
                    scope.defaultBatch = $rootScope.Batch.DefaultBatchSelection;
                });
            }
        }
    });