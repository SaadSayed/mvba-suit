(function () {
    var editBankruptcyInstruction = function ($scope, $routeParams, editService, saveService) {
        var url = '/BankruptcyInstructions/Edit/' + $routeParams.id;

        editService.getItem($scope, url, 'Edit Bankruptcy Instruction');

        $scope.saveBankruptcyInstruction = function () {
            var data = {
                Id: $scope.item.Id
            };
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.PaymentAddressType) && system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.PaymentAddressType.SelectedValue)) {
                data.PaymentAddressTypeKey = $scope.item.PaymentAddressType.SelectedValue.Key;
            }
            saveService.updateItemWithData($scope, '/BankruptcyInstructions/Update', data);
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('BankruptcyInstructionEditCtrl', editBankruptcyInstruction);
})();