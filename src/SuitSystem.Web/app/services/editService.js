angular.module('services.Repository')
    .service('editService', [
        '$rootScope', 'ajax', 'title', 'navigate', 'flash', function ($rootScope, ajax, title, navigate, flash) {
            return {
                getItem: function (scope, getUrl, pageTitle, onSuccess) {
                    if (pageTitle !== undefined) {
                        title.set(pageTitle);
                    }
                    ajax.get(getUrl)
                        .error(function (data, status, error) {
                            console.log(data);
                        })
                        .success(function (response) {
                            if (flash.isError(response)) {
                                // happens on bad id
                                flash.onEvent(response);
                            }
                            else {
                                if (!system.utilities.isUndefinedOrNullOrEmpty(response.Alert)) {
                                    flash.onEvent(response.Alert);
                                }
                                var item = response;
                                if (!system.utilities.isUndefinedOrNullOrEmpty(response.Item)) {
                                    item = response.Item;
                                }
                                scope.item = item;
                                scope.copyOfOriginal = JSON.parse(JSON.stringify(item));
                                if (onSuccess !== undefined) {
                                    onSuccess(item);
                                }
                            }
                        });
                },
                navigateToItem: function (navigateUrl, hasPermission) {
                    if (hasPermission) {
                        navigate.to(navigateUrl);
                    }
                }
            };
        }
    ]);