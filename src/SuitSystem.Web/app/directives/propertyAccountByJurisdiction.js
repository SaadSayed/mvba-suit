angular.module('directives.iMPACT')
    .directive('propertyAccountByJurisdiction', function () {
        return {
            restrict: 'EA',
            scope: {
                record: '=record',
                selectOne: '=?',
                controls: '=?'
            },
            templateUrl: function() {
                return '/app/directives/partials/propertyAccountByJurisdiction.tpl.html?' + window.impactVersion;
            },
            link: function(scope) {
                if (system.utilities.isUndefinedOrNullOrEmpty(scope.selectOne)) {
                    scope.selectOne = false;
                }
                scope.controls = scope.controls || {};

                if (scope.selectOne) {
                    scope.selectAccount = function(record) {
                        scope.controls.selectedRecord = record;
                    };
                }
            }
        };
    });