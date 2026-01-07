angular.module('directives.iMPACT')
    .directive('massMailData', function () {
        return {
            restrict: 'EA',
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/massMailData.tpl.html?' + window.impactVersion;
            },
            link: function (scope) {
                scope.isMassMailCollapsed = false;

                scope.edit_mass_mail_data = scope.is_new;
                scope.editMassMailForm = function () {
                    scope.edit_mass_mail_data = true;
                };

                scope.closeMassMailForm = function () {
                    scope.edit_mass_mail_data = false;
                };
            }
        }
    });
