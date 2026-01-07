(function () {
    var listOffices = function ($scope, listService) {
        $scope.searchFilter = function (office) {
            return listService.searchItem($scope, office);
        };

        $scope.listOffices = function () {
            listService.getItems($scope, '/Offices/List', 'Office List');
        };

        $scope.listOffices();
    };
    var editOffice = function ($scope, $routeParams, editService, saveService) {
        var url = '/Offices/Edit/' + $routeParams.id;
        editService.getItem($scope, url, 'Edit Office');

        $scope.saveOffice = function () {
            var data = saveService.mapItem($scope.item);

            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.OfficeType) && system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.OfficeType.SelectedValue)) {
                data.OfficeTypeKey = $scope.item.OfficeType.SelectedValue.Key;
            }
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.MailingAddress.State) && system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.MailingAddress.State.SelectedValue)) {
                data.MailingAddress.StateKey = $scope.item.MailingAddress.State.SelectedValue.Key;
            }
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.ShippingAddress.State) && system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.ShippingAddress.State.SelectedValue)) {
                data.ShippingAddress.StateKey = $scope.item.ShippingAddress.State.SelectedValue.Key;
            }
            saveService.updateItemWithData($scope, '/Offices/Update', data);
        };
    };
    var newOffice = function ($scope, editService, saveService) {
        editService.getItem($scope, '/Offices/New/', 'New Office');

        $scope.saveOffice = function () {
            var data = saveService.mapItem($scope.item);

            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.OfficeType) && system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.OfficeType.SelectedValue)) {
                data.OfficeTypeKey = $scope.item.OfficeType.SelectedValue.Key;
            }
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.MailingAddress.State) && system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.MailingAddress.State.SelectedValue)) {
                data.MailingAddress.StateKey = $scope.item.MailingAddress.State.SelectedValue.Key;
            }
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.ShippingAddress.State) && system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.ShippingAddress.State.SelectedValue)) {
                data.ShippingAddress.StateKey = $scope.item.ShippingAddress.State.SelectedValue.Key;
            }
            saveService.createItemWithData($scope, '/Offices/Save', data, 'office');
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('OfficesCtrl', listOffices)
        .controller('OfficeEditCtrl', editOffice)
        .controller('OfficeNewCtrl', newOffice)
        ;
})();