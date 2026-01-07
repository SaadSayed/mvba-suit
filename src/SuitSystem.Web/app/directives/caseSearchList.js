angular.module('directives.iMPACT')
    .directive('caseSearchList', function () {
        return {
            restrict: 'EA',
            scope: {
                record: '=record'
            },
            templateUrl: function() {
                return '/app/directives/partials/caseSearchList.tpl.html?' + window.impactVersion;
            }
        };
    });