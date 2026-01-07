angular.module('services.Repository')
    .service('queryService',
        [
            'ajax', '$q', 'flash', function(ajax, $q, flash) {
                return {
                    get: function(scope, getUrl) {
                        var deferred = $q.defer();
                        ajax.get(getUrl)
                            .success(function(response) {
                                if (flash.isError(response.Alert)) {
                                    flash.onEvent(response.Alert);
                                    return;
                                }
                                deferred.resolve(response);
                            });
                        return deferred.promise;
                    },
                    getWithOrWithoutError: function(scope, getUrl) {
                        var deferred = $q.defer();
                        ajax.get(getUrl)
                            .success(function(response) {
                                if (flash.isError(response.Alert)) {
                                    flash.onEvent(response.Alert);
                                }
                                deferred.resolve(response);
                            });
                        return deferred.promise;
                    },
                    post: function(scope, postUrl, data) {
                        var deferred = $q.defer();
                        ajax.post(postUrl, data)
                            .error(function (data, status, error) {
                                console.log(data);
                            })
                            .success(function (response) {
                                if (flash.isError(response.Alert)) {
                                    flash.onEvent(response.Alert);
                                    return;
                                }
                                deferred.resolve(response);
                            });
                        return deferred.promise;
                    },
                    post2: function(scope, postUrl, data, onSuccess) {
                        ajax.post(postUrl, data)
                            .error(function (data, status, error) {
                                console.log(data);
                            })
                            .success(function (response) {
                                if (flash.isError(response.Alert) || flash.isWarning(response.Alert) || flash.isSuccess(response.Alert)) {
                                    flash.onEvent(response.Alert);
                                } else if (flash.isError(response) || flash.isWarning(response) || flash.isSuccess(response)) {
                                    flash.onEvent(response);
                                }
                                if (!system.utilities.isUndefinedOrNullOrEmpty(onSuccess) && (flash.isSuccess(response.Alert) || flash.isSuccess(response) || flash.isEmpty(response.Alert) || flash.isEmpty(response))) {
                                    onSuccess(response);
                                }
                            });
                    },
                    postWithValidation: function(scope, postUrl, data, onSuccess) {
                        var self = this;
                        if (!system.utilities.isUndefinedOrNullOrEmpty(data.Validation)) {
                            scope.validate(data.ClassName, function () {
                                return self.post2(scope, postUrl, data, onSuccess);
                            });
                        } else {
                            return self.post2(scope, postUrl, data, onSuccess);
                        }
                    },
                    postModalWithoutValidation: function(scope, postUrl, data, onSuccess) {
                        ajax.post(postUrl, data)
                            .success(function (response) {
                                flash.clearModalAlert(scope);
                                if (flash.isError(response.Alert) || flash.isWarning(response.Alert)) {
                                    flash.onModalEvent(scope, response.Alert);
                                } else if (flash.isError(response) || flash.isWarning(response)) {
                                    flash.onModalEvent(scope, response);
                                } else {
                                    if (!system.utilities.isUndefinedOrNullOrEmpty(onSuccess) && flash.isSuccess(response.Alert)) {
                                        onSuccess(response);
                                    } else if (!system.utilities.isUndefinedOrNullOrEmpty(onSuccess) && flash.isSuccess(response)) {
                                        onSuccess(response);
                                    }
                                }
                            });
                    },
                    postModal: function(scope, postUrl, data, onSuccess) {
                        var self = this;
                        if (!system.utilities.isUndefinedOrNullOrEmpty(data.Validation)) {
                            scope.validate(data.ClassName, function () {
                                return self.postModalWithoutValidation(scope, postUrl, data, onSuccess);
                            });
                        } else {
                            return self.postModalWithoutValidation(scope, postUrl, data, onSuccess);
                        }
                    }
                };
            }
        ]);