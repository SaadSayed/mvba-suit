angular.module('directives.iMPACT')
    .controller('enableEFileConfigCtrl', function ($scope) {
       $scope.isEnabled = function(value) {
           return value ? "Enabled" : "Disabled";
       };
    })
    .directive('enableEFileConfig', function () {
        return {
            restrict: 'EA',
            require: 'ngModel',
            scope: {
                item: '=ngModel',
                edit: '='
            },
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/enableEFileConfig.tpl.html?' + window.impactVersion;
            },
            controller: 'enableEFileConfigCtrl'
        }
    });