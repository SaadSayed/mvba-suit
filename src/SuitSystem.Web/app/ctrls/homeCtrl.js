(function () {
    var home = function ($scope, editService) {
        editService.getItem($scope, '/Home/Index/', 'iMPACT');
    };
    angular.module('iMPACT.Controllers')
        .controller('HomeCtrl', home);
})();