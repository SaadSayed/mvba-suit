(function () {
    var errorCtrl = function ($scope, $window, $routeParams, flash, title) {
        title.set("Error: "+$routeParams.code);
        $scope.code = $routeParams.code;
        $scope.error = flash.getErrorPageMessage();

        $scope.back = function () {
            $window.history.go(-2);
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('ErrorCtrl', errorCtrl);
})();