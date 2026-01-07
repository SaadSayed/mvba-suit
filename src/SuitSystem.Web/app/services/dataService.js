angular.module('services.Data')
    .factory('flash', function ($rootScope) {
        $rootScope.alert = resetAlert();

        var alertQueue = [];
        var errorPageAlert;

        function displayAlert(alert) {
            if (!system.utilities.isUndefinedOrNull(alert) && !system.utilities.isUndefinedOrNullOrEmpty(alert.Text)) {
                $rootScope.alert = alert;
            // } else {
            //     $rootScope.alert = resetAlert();
            }
        }

        function resetAlert() {
            return {
                Text: null,
                Type: null
            };
        }

        return {
            isEmpty: function() {
                return $rootScope.alert.Text === null;
            },
            isError: function(alert) {
                return !system.utilities.isUndefinedOrNull(alert) && alert.Type === 'danger';
            },
            isSuccess: function(alert) {
                return !system.utilities.isUndefinedOrNull(alert) && alert.Type === 'success';
            },
            isWarning: function(alert) {
                return !system.utilities.isUndefinedOrNull(alert) && alert.Type === 'warning';
            },
            onError: function(alert) {
                $rootScope.alert = resetAlert();
                if (!system.utilities.isUndefinedOrNull(alert)) {
                    if (alert.Type !== 'success') {
                        displayAlert(alert);
                    }
                }
            },
            onEvent: function(alert) {
                displayAlert(alert);
            },
            onRedirect: function(alert) {
                alertQueue.push(alert);
                localStorage.setItem('alertQueue', JSON.stringify(alertQueue));
            },
            onRedirectToErrorPage: function(alert) {
                errorPageAlert = alert;
                localStorage.setItem('errorPageAlert', JSON.stringify(errorPageAlert));
            },
            display: function() {
                $rootScope.alert = resetAlert();
                alertQueue = localStorage.getItem('alertQueue') !== null
                    ? JSON.parse(localStorage.getItem('alertQueue'))
                    : [];
                if (alertQueue.length > 0) {
                    var alert = alertQueue.shift();
                    localStorage.setItem('alertQueue', JSON.stringify(alertQueue));
                    displayAlert(alert);
                }
            },
            getErrorPageMessage: function() {
                $rootScope.alert = resetAlert();
                errorPageAlert = localStorage.getItem('errorPageAlert') !== null
                    ? JSON.parse(localStorage.getItem('errorPageAlert'))
                    : null;
                if (errorPageAlert !== null) {
                    localStorage.setItem('errorPageAlert', JSON.stringify(errorPageAlert));
                    return errorPageAlert;
                }
                return {};
            },
            clear: function() {
                $rootScope.alert = resetAlert();
            }
        };
    })
    .factory('title', function ($rootScope) {
        return {
            set: function (title) {
                if (title !== undefined) {
                    $rootScope.title = title;
                }
            }
        };
    })
    .factory('mapper', function ($filter) {
        return {
            map: function (source) {
                return objectMapper(source);
            },
            formatServerSentData: function (source) {
                return formatServerSentData(source);
            },
            formatToTrackChanges: function (source, propertiesToIgnore) {
                if (system.utilities.isUndefinedOrNullOrEmpty(propertiesToIgnore)) {
                    propertiesToIgnore = [];
                }
                return formatToTrackChanges(source, propertiesToIgnore);
            }
        };

        function objectMapper(source) {
            var destination = {};
            for (var prop in source) {
                if (!underscore.isArray(source[prop])) {
                    if (underscore.isObject(source[prop])) {
                        destination[prop] = objectMapper(source[prop]);
                    }
                    else {
                        destination[prop] = source[prop];
                    }
                }
            }
            return destination;
        }

        function formatServerSentData(source) {
            var destination;
            if (source == null || !underscore.isObject(source)) {
                if (typeof source === 'string' && source.lastIndexOf('/Date(', 0) === 0) {
                    return system.utilities.parseDate(source);
                }
                return source;
            }
            if (underscore.isDate(source)) {
                destination = new Date();
                destination.setTime(source.getTime());
                return destination;
            }
            if (underscore.isArray(source)) {
                destination = [];
                var length = source.length;
                for (var i = 0; i < length; i++) {
                    destination[i] = formatServerSentData(source[i]);
                }
                return destination;
            }
            if (underscore.isObject(source)) {
                destination = {};
                for (var prop in source) {
                    if (prop === 'Values') {
                        destination[prop] = [];
                    }
                    else if (prop === 'Validation' || prop === 'Previous' || prop === 'Next') {
                        destination[prop] = {};
                    }
                    else {
                        destination[prop] = formatServerSentData(source[prop]);
                    }
                }
                return destination;
            }
            return null;
        }

        function formatToTrackChanges(source, propertiesToIgnore) {
            var destination;
            if (source == null) {
                return "";
            }
            if (!underscore.isObject(source)) {
                var str = source.toString();
                var re = /\/Date\(([0-9]*)\)\//;
                var regexMatch = str.match(re);
                if (system.utilities.isNotUndefinedOrNullOrEmpty(str) && regexMatch) {
                    return $filter('date')(new Date(parseInt(regexMatch[1])), "MM/dd/yyyy");
                }
                return str;
            }
            if (underscore.isDate(source)) {
                destination = new Date();
                destination.setTime(source.getTime());
                return destination.toString();
            }
            if (underscore.isArray(source)) {
                destination = [];
                var length = source.length;
                for (var i = 0; i < length; i++) {
                    destination[i] = formatToTrackChanges(source[i], propertiesToIgnore);
                }
                return destination;
            }
            if (underscore.isObject(source)) {
                destination = {};
                for (var prop in source) {
                    if (prop === 'Values' || prop === 'Validation' || prop === 'Alert' || prop === 'Message' || underscore.contains(propertiesToIgnore, prop)) {
                        continue;
                    }
                    else {
                        if (prop === 'SelectedValues') {
                            var newPropertiesToIgnore = propertiesToIgnore.slice();
                            newPropertiesToIgnore.push('OrderNumber');
                            destination[prop] = formatToTrackChanges(source[prop], newPropertiesToIgnore);
                        }
                        else {
                            destination[prop] = formatToTrackChanges(source[prop], propertiesToIgnore);
                        }
                    }
                }
                return destination;
            }
            return null;
        }
    });