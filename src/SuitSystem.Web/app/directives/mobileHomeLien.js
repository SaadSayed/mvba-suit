angular.module('directives.iMPACT')
    .controller('mobileHomeLienCtrl', function ($scope) {
        $scope.edit = false;

        $scope.editForm = function () {
            $scope.edit = true;
            angular.element('#collapseMobileHomeLien').collapse('show');
        };

        $scope.closeForm = function () {
            $scope.edit = false;
        };

        $scope.hideMobileHomeLien = function() {
            return system.utilities.isUndefinedOrNullOrEmpty($scope.model.Number);
        };
    })
    .directive('mobileHomeLien', function () {
        return {
            restrict: 'EA',
            scope: {
                model: '=ngModel',
                canEdit: '=canEdit'
            },
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/mobileHomeLien.tpl.html?' + window.impactVersion;
            },
            controller: 'mobileHomeLienCtrl'
        }
    });