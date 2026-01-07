angular.module('directives.iMPACT')
    .directive('sideMenuDisplay', function ($location, $rootScope) {
        return {
            restrict: 'A',
            replace: true,
            link: function (scope, elem) {
                var referenceTypes = underscore.map(elem.find("a"), function (referenceType) {
                    if (system.utilities.isUndefinedOrNullOrEmpty(referenceType)) {
                        return "";
                    }
                    var urlSplits = referenceType.href.split('/');
                    var newArray = system.utilities.cleanArray(urlSplits);
                    var length = newArray.length;
                    if (length > 0) {
                        return newArray[length -1];
                    }
                    return "";
                });
                $rootScope.menuCount = 0;
                scope.$watch(function () {
                    return $location.path();
                }, function () {
                    $rootScope.menuCount = $rootScope.menuCount + 1;
                    // there are 3 panel-collapse panels on the side menu
                    if (($rootScope.menuCount % 3) === 1) {
                      $rootScope.showSideMenu = false;
                    }
                    var urlType = $location.path().split("/")[1];
                    urlType = urlType.substr(0, urlType.length - 1);
                    for(var i = 0; i < referenceTypes.length; i++) {
                        if (referenceTypes[i].indexOf(urlType) > -1) {
                            elem.addClass('in');
                            $rootScope.showSideMenu = true;
                            return;
                        }
                    }
                }, true);
            }
        }
    });