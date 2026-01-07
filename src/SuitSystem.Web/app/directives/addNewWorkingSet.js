angular.module('directives.iMPACT')
    .controller('addNewWorkingSetCtrl', function ($scope, $rootScope, flash, workingSetService, queryService) {
        $scope.isSale = function () {
            if ($rootScope.WorkingSet) {
                return $rootScope.WorkingSet.AddWorkingSet.WorkingSetType.SelectedValue.Key === 'sale';
            }
            else {
                return false;
            }
        };
        $scope.isSetting = function () {
            if ($rootScope.WorkingSet) {
                return $rootScope.WorkingSet.AddWorkingSet.WorkingSetType.SelectedValue.Key === 'setting';
            }
            else {
                return false;
            }
        };
        $scope.addWorkingSet = function () {
            workingSetService.addNewWorkingSet($scope, $rootScope.WorkingSet.AddWorkingSet);
        };

        $scope.updateCourtsForCounty = function() {
            workingSetService.updateCourtsForCounty($scope, $rootScope.WorkingSet.AddWorkingSet.County.SelectedValue.Id, $rootScope.WorkingSet.AddWorkingSet.CourtType.SelectedValue, function(response) {
                $rootScope.WorkingSet.AddWorkingSet.CourtNumber = response;
            });
        };

        $scope.changeDefaultWorkingSet = function () {
            var workingSet = {
                DefaultWorkingSetId: $scope.defaultWorkingSet.SelectedId
            };
            queryService.postWithValidation($scope, '/WorkingSets/SetActive', workingSet, function(response) {
                flash.onEvent(response.Alert);
                workingSetService.refreshWorkingSets(response);
                system.utilities.closeModal("changeDefaultWorkingSetModal");
            });
        };
    })
    .directive('addNewWorkingSet', function ($rootScope) {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function() {
                return '/app/directives/partials/addNewWorkingSet.tpl.html?' + window.impactVersion;
            },
            controller: 'addNewWorkingSetCtrl',
            link: function(scope) {
                scope.$watch('WorkingSet.DefaultWorkingSetSelection', function() {
                    if ($rootScope.WorkingSet !== undefined && $rootScope.WorkingSet.DefaultWorkingSetSelection !== undefined) {
                            scope.defaultWorkingSet = $rootScope.WorkingSet.DefaultWorkingSetSelection;
                        }
                    });
                scope.$watch('WorkingSet.AddWorkingSet', function() {
                        if ($rootScope.WorkingSet !== undefined && $rootScope.WorkingSet.AddWorkingSet !== undefined) {
                            scope.newWorkingSet = $rootScope.WorkingSet.AddWorkingSet;
                        }
                    });
                angular.element('#addWorkingSetModal').on('show.bs.modal', function () {
                        scope.newWorkingSet = $rootScope.WorkingSet.AddWorkingSet;
                    });
                angular.element('#changeDefaultWorkingSetModal').on('show.bs.modal', function () {
                        scope.defaultWorkingSet = $rootScope.WorkingSet.DefaultWorkingSetSelection;
                    });
            }
        };
    });