angular.module('directives.common')
    .directive('navigate', function ($location, $window, $document) {
        return {
            restrict: 'A',
            scope: {
                url: '=navigate'
            },
            replace: true,
            link: function (scope, elem, attr) {
                var selectedText = '';

                var getSelectedText = function () {
                    var text = '';
                    if ($window.getSelection) {
                        text = $window.getSelection();
                    }
                    else if (document.getSelection) {
                        text = $document.getSelection();
                    }
                    else if (document.selection) {
                        text = $document.selection.createRange().text;
                    }
                    return text;
                };

                var getUrl = function (url, isAngular) {
                    if (isAngular !== 'true') {
                        return '/#' + url;
                    }
                    else {
                        return url.replace('/#', '');
                    }
                };

                elem.bind('mouseup', function () {
                    selectedText = getSelectedText().toString();
                });

                elem.bind('contextmenu', function (e) {
                    if (selectedText === '') {
                        e.preventDefault();
                        $window.open(getUrl(scope.url, attr.nonAngular), '_blank');
                    }
                });

                elem.click(function () {
                    if (attr.canClick !== 'true') {
                        return;
                    }
                    if (selectedText === '') {
                        scope.$apply(function () {
                            $location.path(scope.url);
                        });
                    }
                });

                if (attr.nonAngular === 'true') {
                    scope.$on('$locationChangeStart', function (e) {
                        var newPath = $location.absUrl().replace('/#', '');
                        e.preventDefault();
                        window.location.href = newPath;
                    });
                }
            }
        }
    });