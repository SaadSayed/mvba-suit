angular.module('directives.common')
    .directive('typeaheadBloodhound', function () {
        return {
            restrict: 'A',
            link: function (scope, elem, attr) {
                    var input = angular.element(elem[0]);

                    var initialize = function(url) {
                        input.typeahead("destroy");

                        if (system.utilities.isNotUndefinedOrNullOrEmpty(url)) {
                            var searches = new Bloodhound({
                                datumTokenizer: function (d) {
                                    return Bloodhound.tokenizers.whitespace(d.name);
                                },
                                queryTokenizer: Bloodhound.tokenizers.whitespace,
                                prefetch: {
                                    url: url,
                                    filter: function (list) {
                                        return $.map(list, function (value) {
                                            return {name: value};
                                        });
                                    }
                                },
                                limit: 20,
                                ttl: 4,
                                highlight: true
                            });

                            searches.initialize();

                            angular.element(elem[0]).typeahead(null, {
                                name: "search",
                                displayKey: 'name',
                                source: searches.ttAdapter()
                            });
                        }
                };

                scope.$watch('helperUrl', function () {
                    initialize(scope.helperUrl);
                });
            }
        }
    });