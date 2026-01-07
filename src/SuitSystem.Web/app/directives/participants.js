angular.module('directives.iMPACT')
    .directive('participants', function () {
        return {
            restrict: 'EA',
            scope: {
                bankruptcyCaseId: '=bankruptcyCaseId',
                id: '=?',
                canAddNew: '=?',
                entity: '=entity',
                title: '=title',
                items: '=ngModel'
            },
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/participants.tpl.html?' + window.impactVersion;
            },
            link: function(scope) {
                scope.showLessAttorneys = true;
            }
        }
    });
