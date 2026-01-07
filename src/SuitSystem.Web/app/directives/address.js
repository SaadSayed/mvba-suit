angular.module('directives.iMPACT')
    .controller('addressCtrl', function ($scope, ajax, mapper, flash) {
        $scope.accumailFailed = false;
        $scope.lastAddressAccumailed = "";
        $scope.preventAccumail = false;
        $scope.showCountry = system.utilities.isUndefinedOrNullOrEmpty($scope.showCountry) ? false : $scope.showCountry;

        $scope.accumailAddress = function () {
            var address = {
                Country: $scope.address.Country,
                Street: $scope.address.Street,
                City: $scope.address.City,
                CountyName: $scope.address.CountyName,
                State: $scope.address.State,
                ZipCode: $scope.address.ZipCode,
                ZipPlus: $scope.address.ZipPlus
            };

            if ($scope.showCountry && address.Country.SelectedValue.Key !== 'us'
                || (system.utilities.isUndefinedOrNullOrEmpty(address.Street) || system.utilities.isUndefinedOrNullOrEmpty(address.ZipCode))
                && (system.utilities.isUndefinedOrNullOrEmpty(address.Street) || system.utilities.isUndefinedOrNullOrEmpty(address.City)
                    || system.utilities.isUndefinedOrNullOrEmpty(address.State))) {
                    $scope.$broadcast('go-to-city');
                    return;
            }

            if (system.utilities.isUndefinedOrNullOrEmpty($scope.address.ZipCode) &&
                (system.utilities.isUndefinedOrNullOrEmpty($scope.address.State) ||
                system.utilities.isUndefinedOrNullOrEmpty($scope.address.State.SelectedValue) ||
                system.utilities.isUndefinedOrNullOrEmpty($scope.address.State.SelectedValue.Key))) {
                return;
            }

            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.address.State) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.address.State.SelectedValue) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.address.State.SelectedValue.Key)) {
                address.StateKey = $scope.address.State.SelectedValue.Key;
            }

            address = mapper.formatServerSentData(address); // clear ddl list values

            var addressForComparison = {
                Street: address.Street,
                City: address.City,
                State: address.State,
                CountyName: $scope.address.CountyName,
                ZipCode: address.ZipCode,
                ZipPlus: address.ZipPlus
            };
            var stringAddress = JSON.stringify(addressForComparison);
            if ($scope.preventAccumail ||
                $scope.lastAddressAccumailed === stringAddress) {
                return;
            }
            $scope.preventAccumail = true;
            $scope.lastAddressAccumailed = stringAddress;
            ajax.post('/Address/AccumailAddress/', address).success(function (response) {
                flash.onError(response.Alert);
                if (flash.isError(response.Alert)) {
                    if (!$scope.accumailFailed && $scope.goToCity !== undefined) {
                        $scope.goToCity();
                    }
                    $scope.accumailFailed = true;
                    $scope.preventAccumail = false;
                }
                if (response.Street !== address.Street) {
                    $scope.address.Street = address.Street;
                    $scope.address.AccumailedStreet = response.Street;
                }
                if (response.City !== address.City) {
                    if (system.utilities.isUndefinedOrNullOrEmpty(address.City)) {
                        $scope.address.City = response.City;
                    } else {
                        $scope.address.City = address.City;
                        $scope.address.AccumailedCity = response.City;
                    }
                }
                if (response.CountyName !== $scope.address.CountyName) {
                    if (system.utilities.isUndefinedOrNullOrEmpty($scope.address.CountyName)) {
                        $scope.address.CountyName = response.CountyName;
                    } else {
                        $scope.address.AccumailedCountyName = response.CountyName;
                    }
                }
                if (system.utilities.isNotUndefinedOrNullOrEmpty(response.State)) {
                    $scope.address.State.SelectedValue = response.State.SelectedValue;
                }
                if (system.utilities.isNotUndefinedOrNullOrEmpty(response.ZipCode)) {
                    $scope.address.ZipCode = response.ZipCode;
                }
                if (system.utilities.isNotUndefinedOrNullOrEmpty(response.ZipPlus)) {
                    $scope.address.ZipPlus = response.ZipPlus;
                }

                $scope.preventAccumail = false;
            });
        };
        $scope.hasAccumailedStreet = function () {
            return !system.utilities.isUndefinedOrNull($scope.address)
                && !system.utilities.isUndefinedOrNull($scope.address.AccumailedStreet);
        };
        $scope.hasAccumailedCity = function () {
            return !system.utilities.isUndefinedOrNull($scope.address) &&
                !system.utilities.isUndefinedOrNull($scope.address.AccumailedCity);
        };
        $scope.hasAccumailedCounty = function () {
            return !system.utilities.isUndefinedOrNull($scope.address) &&
                !system.utilities.isUndefinedOrNull($scope.address.AccumailedCountyName);
        };
        $scope.updateStreet = function () {
            $scope.address.Street = $scope.address.AccumailedStreet;
            $scope.address.AccumailedStreet = null;
        };
        $scope.updateCity = function () {
            $scope.address.City = $scope.address.AccumailedCity;
            $scope.address.AccumailedCity = null;
        };
        $scope.updateCounty = function () {
            $scope.address.CountyName = $scope.address.AccumailedCountyName;
            $scope.address.AccumailedCountyName = null;
        };
        $scope.clearAddress = function () {
            $scope.preventAccumail = true;
            $scope.address.AccumailedCity = null;
            $scope.address.AccumailedCountyName = null;
            $scope.address.AccumailedStreet = null;

            $scope.address.CountryName = '';
            $scope.address.Street = '';
            $scope.address.City = '';
            $scope.address.CountyName = '';
            if (!system.utilities.isUndefinedOrNull($scope.address.State)) {
                $scope.address.State.SelectedValue = {
                    Key: null,
                    Value: 'Select'
                };
            }
            $scope.address.ZipCode = '';
            $scope.address.ZipPlus = '';
            $scope.address.PostalCode = '';

            $scope.preventAccumail = false;
            $scope.$broadcast('clear-address');
        };

        $scope.updateStates = function() {
            var countryType = $scope.address.Country.SelectedValue.Key;

            var data = {
                CountryKey: countryType
            };

            if (countryType === 'us' || countryType === 'ca' || countryType === 'mx' || countryType === 'as') {
                ajax.post('/Address/GetStatesForCountry/', data).success(function (result) {
                    $scope.address.State.Values = result.Items;
                    $scope.address.State.SelectedValue = {
                        Key: null,
                        Value: 'Select'
                    };
                });
            }
        };

        $scope.get_usps_link = function () {
            if (system.utilities.isUndefinedOrNullOrEmpty($scope.address)) {
                return "https://tools.usps.com/go/ZipLookupAction!input.action?mode=1&refresh=false&isEdit=true";
            }
            var stateKey = system.utilities.isUndefinedOrNull($scope.address.State) || system.utilities.isUndefinedOrNull($scope.address.State.SelectedValue) ? '': $scope.address.State.SelectedValue.Key;

            return "https://tools.usps.com/go/ZipLookupResultsAction!input.action?resultMode=1&companyName=&address1=" + encodeURIComponent($scope.address.Street) +
                "&address2=&city=" + encodeURIComponent($scope.address.City) +
                "&state=" + encodeURIComponent(stateKey) +
                "&urbanCode=&postalCode=&zip=" + encodeURIComponent($scope.address.ZipCode);
        };

        $scope.hasAddress = function() {
            if (system.utilities.isUndefinedOrNullOrEmpty($scope.address)) {
                return true;
            }
            return system.utilities.isUndefinedOrNullOrEmpty($scope.address.Street) && system.utilities.isUndefinedOrNullOrEmpty($scope.address.City) &&
                system.utilities.isUndefinedOrNullOrEmpty($scope.address.CountyName) &&
                (system.utilities.isUndefinedOrNullOrEmpty($scope.SelectedValue) || system.utilities.isUndefinedOrNullOrEmpty($scope.SelectedValue.Key)) &&
                system.utilities.isUndefinedOrNullOrEmpty($scope.address.ZipCode) && system.utilities.isUndefinedOrNullOrEmpty($scope.address.ZipPlus);
        };
    })
    .directive('address', function () {
        return {
            restrict: 'E',
            require: 'ngModel',
            scope: {
                address: '=ngModel',
                label: '=',
                prefix: '=',
                showCounty: '=',
                showCountry: '=',
                fieldLength: '=',
                hideCareOf: '='
            },
            replace: true,
            controller: 'addressCtrl',
            templateUrl: function() {
                return '/app/directives/partials/address.tpl.html?' + window.impactVersion;
            },
            link: function(scope, elem) {
                scope.lengthClass = scope.fieldLength === 'long' ? 'textbox_600px' : 'textbox_400px';

                scope.parsed_prefix = system.utilities.isUndefinedOrNullOrEmpty(scope.prefix) ? '' : scope.prefix + '_';

                scope.goToZipCode = function() {
                    if (elem.find(".addressClear") !== document.activeElement) {
                        elem.find(".zipCode").focus();
                    }
                };

                scope.goToState = function() {
                    if (system.utilities.isNotUndefinedOrNullOrEmpty(scope.address.City)) {
                        if (scope.showCounty) {
                            elem.find(".countyName").focus();
                        } else {
                            elem.find(".state").focus();
                        }
                    }
                };

                scope.goToCity = function() {
                    elem.find(".city").focus();
                };

                scope.$on('go-to-city',
                    function() {
                        if (!system.utilities.isUndefinedOrNullOrEmpty(scope.address.Street) &&
                            system.utilities.isUndefinedOrNullOrEmpty(scope.address.City)) {
                            setTimeout(function() {
                                if (system.utilities.isUndefinedOrNullOrEmpty(scope.address.ZipCode)) {
                                    elem.find(".city").focus();
                                }
                            });
                        }
                    });

                scope.$on('clear-address',
                    function() {
                        setTimeout(function() {
                            elem.find(".street").focus();
                        });
                    });
            }
        };
    });