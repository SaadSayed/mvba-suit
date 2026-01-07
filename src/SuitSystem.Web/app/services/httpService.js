angular.module('services.Http')
    .factory('ajax', ['$http', function ($http) {
        return {
            post: function (url, data) {
                return $http({
                    method: 'POST',
                    data: data,
                    url: url
                });
            },
            get: function (url) {
                return $http({
                    method: 'GET',
                    url: url
                });
            },
            hasNoPendingHttpRequests: function () {
                return $http.pendingRequests.length === 0;
            },
            hasPendingHttpRequests: function () {
                return $http.pendingRequests.length > 0;
            },
            hasPendingRequestForUrl: function (url) {
                var match = underscore.find($http.pendingRequests, function (request) {
                    return request.url.indexOf(url) > -1;
                });
                return match !== undefined;
            }
        }
    }])
    .factory('navigate', ['$location', '$route', '$window', function ($location, $route, $window) {
        return {
            to: function (url) {
                $window.location.href = '/#' + url;
                // $location.url(url);
            },
            toReact: function (url) {
                $window.location.href = '/UI' + url;
                // $location.url(url);
            },
            url: function () {
                return $location.url();
            },
            toUrl: function (url) {
                return $location.url(url);
            },
            withUrlChange: function (scope, url) {
                $location.path(url);
                scope.$on('$locationChangeStart', function(e) {
                    var newPath = $location.absUrl().replace('/#', '');
                    e.preventDefault();
                    $window.location.href = newPath;
                });
            },
            reload: function () {
                $route.reload();
            }
        }
    }]);
