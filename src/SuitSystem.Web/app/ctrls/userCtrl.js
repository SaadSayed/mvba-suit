(function () {
    var listUsers = function ($scope, listService, queryService, flash, ajax) {
        $scope.searchFilter = function (user) {
            return listService.searchItem($scope, user);
        };

        $scope.listUsers = function () {
            listService.getItems($scope, '/Users/List', 'User List');
        };

        $scope.listUsers();

        $scope.listAll = function () {
            if ($scope.showAllUsers) {
                queryService.post($scope, "/Users/ListAll").then(function (response) {
                    $scope.items = response.Items;
                });
            }
            else {
                $scope.listUsers();
            }
        };

        $scope.clearEFileTexasUserCodeCache = function() {
            queryService.post($scope, '/Users/ClearEFileTexasUserCodeCache').then(function(response) {
                flash.onEvent(response);
            });
        };
    };
    var editUser = function ($scope, $routeParams, editService, saveService, navigate) {
        $scope.passwordType = 'password';

        var url = '/Users/Edit/' + $routeParams.id;
        editService.getItem($scope, url, 'Edit User');

        $scope.saveUser = function () {
            var data = saveService.mapItem($scope.item);

            saveService.updateItemWithData($scope, '/Users/Update', data);
        };

        $scope.cloneUser = function () {
            saveService.updateItem($scope, '/Users/Clone', function() {
                navigate.to('/users/');
            });
        };

        $scope.showPassword = function () {
            if ($scope.passwordType === 'password') {
                $scope.passwordType = 'text';
            }
            else {
                $scope.passwordType = 'password';
            }
        };
    };
    var newUser = function ($scope, editService, saveService) {
        editService.getItem($scope, '/Users/New/', 'New User');

        $scope.saveUser = function () {
            var data = saveService.mapItem($scope.item);

            saveService.createItemWithData($scope, '/Users/Save', data, 'user');
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('UsersCtrl', listUsers)
        .controller('UserEditCtrl', editUser)
        .controller('UserNewCtrl', newUser)
        ;
})();