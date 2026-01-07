'use strict';

describe('printService.services.Repository.spec', function () {
    beforeEach(module('services.Http'));
    beforeEach(module('services.Repository'));

    var scope, $httpBackend, $window, flash, rootScope, printService, printUrl, downloadUrl, errorLogger;

    beforeEach(module('services.Data', function ($provide) {
        flash = jasmine.createSpyObj('flash', ['isError', 'onEvent']);
        errorLogger = jasmine.createSpyObj('errorLogger', ['log']);
        rootScope = {
            alert: null
        };
        $provide.value('flash', flash);
        $provide.value('errorLogger', errorLogger);
    }));

    beforeEach(inject(function (_printService_, $rootScope, _$httpBackend_, _$window_, _flash_) {
        rootScope = $rootScope;
        scope = $rootScope.$new();
        $httpBackend = _$httpBackend_;
        $window = _$window_;
        flash = _flash_;
        printService = _printService_;
        printUrl = '/Clerks/PrintLabel';
        downloadUrl = '';
        scope.item = {
            Id: 5
        };

        scope.filteredItems = [
            {
                Id: 1,
                Selected: false
            },
            {
                Id: 2,
                Selected: true
            },
            {
                Id: 3,
                Selected: false
            }
        ];

        scope.resetButtonProcessing = function () {
            return true;
        };
    }));

    afterEach(function () {
        $httpBackend.verifyNoOutstandingExpectation();
        $httpBackend.verifyNoOutstandingRequest();
    });

    describe('when asked to print label', function () {
        it('should print label', function () {
            var data = {
                Id: scope.item.Id
            };

            flash.isError.and.returnValue(false);
            spyOn($window, 'open');
            $httpBackend.when('POST', printUrl, data).respond(201);
            printService.printItem(scope, printUrl, downloadUrl);
            $httpBackend.flush();
        });

        it('should not print label', function () {
            var data = {
                Id: scope.item.Id
            };
            var alert = {
                Type: 'danger',
                Text: 'text'
            };
            flash.isError.and.returnValue(true);
            flash.onEvent.and.callFake(function() {
                rootScope.alert = alert;
            });

            spyOn($window, 'open');
            $httpBackend.when('POST', printUrl, data).respond(201);
            printService.printItem(scope, printUrl, downloadUrl);
            $httpBackend.flush();

            expect(rootScope.alert).toEqual(alert);
        });
    });

    describe('when asked to print labels', function () {
        it('should print labels', function () {
            var data = {
                ItemIds: [scope.filteredItems[1].Id]
            };
            flash.isError.and.returnValue(false);
            spyOn($window, 'open');
            $httpBackend.when('POST', printUrl, data).respond(201);
            printService.printItems(scope, printUrl, downloadUrl);
            $httpBackend.flush();
        });

        it('should print labels', function () {
            var data = {
                ItemIds: [scope.filteredItems[1].Id]
            };
            var alert = {
                Type: 'danger',
                Text: 'text'
            };
            flash.isError.and.returnValue(true);
            flash.onEvent.and.callFake(function() {
                rootScope.alert = alert;
            });
            spyOn($window, 'open');
            $httpBackend.when('POST', printUrl, data).respond(201);
            printService.printItems(scope, printUrl, downloadUrl);
            $httpBackend.flush();

            expect(rootScope.alert).toEqual(alert);
        });
    });
});

describe('deleteService.services.Repository.spec', function () {
    beforeEach(module('services.Http'));
    beforeEach(module('services.Repository'));

    var scope, rootScope, $httpBackend, deleteService, deleteUrl, redirectUrl, flash, navigate, alert, response;

    beforeEach(module('services.Data', function ($provide) {
        flash = jasmine.createSpyObj('flash', ['isError', 'onEvent', 'onRedirect']);
        alert = {
            Type: 'success',
            Text: 'Success'
        };
        $provide.value('flash', flash);
    }));

    beforeEach(module('services.Data', function ($provide) {
        navigate = jasmine.createSpyObj('navigate', ['to']);
        navigate.to.and.callFake(function () {
        });
        $provide.value('navigate', navigate);
    }));

    beforeEach(inject(function (_deleteService_, $rootScope, _$httpBackend_) {
        rootScope = $rootScope;
        scope = $rootScope.$new();
        $httpBackend = _$httpBackend_;
        deleteService = _deleteService_;
        deleteUrl = '/Clerks/Delete';
        redirectUrl = '/Clerks/List';
        scope.item = {
            Id: 5
        };

        scope.filteredItems = [
            {
                Id: 1,
                Selected: false
            },
            {
                Id: 2,
                Selected: true
            },
            {
                Id: 3,
                Selected: false
            }
        ];

        scope.items = scope.filteredItems;
    }));

    afterEach(function () {
        $httpBackend.verifyNoOutstandingExpectation();
        $httpBackend.verifyNoOutstandingRequest();
    });

    describe('when asked to delete an item', function () {
        it('should delete the item and redirect to list page', function () {
            var data = {
                Id: scope.item.Id
            };
            response = alert;
            flash.isError.and.callFake(function () {
                return false;
            });
            flash.onRedirect.and.callFake(function () {
                rootScope.alert = response;
            });

            $httpBackend.when('POST', deleteUrl, data).respond(201, response);
            deleteService.deleteItem(scope, deleteUrl, redirectUrl);
            $httpBackend.flush();

            expect(flash.onRedirect).toHaveBeenCalledWith(response);
            expect(navigate.to).toHaveBeenCalledWith(redirectUrl);
            expect(rootScope.alert.Type).toEqual(response.Type);
        });

        it('should display an error message if delete fails', function () {
            var data = {
                Id: scope.item.Id
            };
            response = {
                Type: 'danger',
                Text: 'Error'
            };
            flash.isError.and.callFake(function () {
                return true;
            });
            flash.onEvent.and.callFake(function () {
                rootScope.alert = response;
            });

            $httpBackend.when('POST', deleteUrl, data).respond(201, response);
            deleteService.deleteItem(scope, deleteUrl, redirectUrl);
            $httpBackend.flush();

            expect(flash.onEvent).toHaveBeenCalledWith(response);
            expect(navigate.to).not.toHaveBeenCalledWith(redirectUrl);
            expect(rootScope.alert.Type).toEqual(response.Type);
        });
    });

    describe('when asked to delete items', function () {
        it('should delete selected items', function () {
            var data = {
                ItemIds: [scope.filteredItems[1].Id]
            };

            expect(scope.items.length).toEqual(3);
            $httpBackend.when('POST', deleteUrl, data).respond(201, response);
            deleteService.deleteItems(scope, deleteUrl);
            $httpBackend.flush();

            expect(flash.onEvent).toHaveBeenCalledWith(response);
            expect(scope.items.length).toEqual(2);
        });
    });
});

describe('saveService.services.Repository.spec', function () {
    beforeEach(module('services.Http'));
    beforeEach(module('services.Repository'));

    var scope, response, $httpBackend, $window, mapper, flash, saveService, item, mappedItem, rootScope, alert, navigate;

    beforeEach(function () {
        item = {
            Id: 5,
            Validation: {
                HasErrors: false
            }
        };
        alert = {
            Type: 'success',
            Text: 'Success'
        };
    });

    beforeEach(module('services.Data', function ($provide) {
        mapper = jasmine.createSpyObj('mapper', ['formatServerSentData']);
        mappedItem = item;
        mapper.formatServerSentData.and.callFake(function () {
            return mappedItem;
        });
        $provide.value('mapper', mapper);
    }));

    beforeEach(module('services.Data', function ($provide) {
        flash = jasmine.createSpyObj('flash', ['isError', 'onEvent', 'onRedirect']);
        mappedItem = item;
        rootScope = {
            alert: null
        };
        $provide.value('flash', flash);
    }));

    beforeEach(module('services.Data', function ($provide) {
        navigate = jasmine.createSpyObj('navigate', ['to', 'reload']);
        navigate.to.and.callFake(function () {
        });
        navigate.reload.and.callFake(function () {
        });
        $provide.value('navigate', navigate);
    }));

    beforeEach(inject(function (_saveService_, _$httpBackend_, _mapper_, _flash_, _$window_, _$rootScope_) {
        scope = _$rootScope_.$new();
        $httpBackend = _$httpBackend_;
        $window = _$window_;
        mapper = _mapper_;
        saveService = _saveService_;
        flash = _flash_;
        scope.item = item;
    }));

    afterEach(function () {
        $httpBackend.verifyNoOutstandingRequest();
        $httpBackend.verifyNoOutstandingExpectation();
    });

    describe('when asked to update an item', function () {
        it('should save the item if there are no validation errors', function () {
            scope.item.Validation = {};
            var className = scope.item.ClassName;
            scope.validate = function(className, delegate) {
                delegate();
            };

            response = alert;
            flash.onEvent.and.callFake(function () {
                rootScope.alert = response;
            });
            var updateUrl = '/Clerks/Update';

            $httpBackend.when('POST', updateUrl, mappedItem).respond(201, response);
            saveService.updateItem(scope, updateUrl);
            $httpBackend.flush();

            expect(flash.onEvent).toHaveBeenCalledWith(response);
            expect(rootScope.alert.Type).toEqual(response.Type);
        });

        it('should not save the item if there is any validation error', function () {
            scope.item.Validation = {};
            scope.validate = function(delegate) {
            };

            response = alert;
            flash.onEvent.and.callFake(function () {
                rootScope.alert = response;
            });

            var updateUrl = '/Clerks/Update';
            $httpBackend.when('POST', updateUrl, mappedItem).respond(201, response);
            saveService.updateItem(scope, updateUrl);

            expect(flash.onEvent).not.toHaveBeenCalledWith(response);
            expect(flash.onRedirect).not.toHaveBeenCalledWith(response);
            expect(rootScope.alert).toBeNull();
        });

        it('should save the item if there is no validation to perform', function () {
            scope.item.Validation = undefined;
            response = alert;
            flash.onEvent.and.callFake(function () {
                rootScope.alert = response;
            });
            var updateUrl = '/Clerks/Update';

            $httpBackend.when('POST', updateUrl, mappedItem).respond(201, response);
            saveService.updateItem(scope, updateUrl);
            $httpBackend.flush();

            expect(flash.onEvent).toHaveBeenCalledWith(response);
            expect(rootScope.alert.Type).toEqual(response.Type);
        });
    });

    describe('when asked to create an item', function () {
        it('should save the item and redirect to edit page if there are no errors', function () {
            scope.item.Validation = {};
            var className = scope.item.ClassName;
            scope.validate = function(className, delegate) {
                delegate();
            };
            response = {
                Id: 3,
                Alert: alert
            };
            flash.isError.and.callFake(function () {
                return false;
            });
            flash.onRedirect.and.callFake(function () {
                rootScope.alert = response.Alert;
            });
            var saveUrl = '/Clerks/Save';
            var routePart = 'clerk';
            var redirectUrl = '/' + routePart + '/' + response.Id + '/edit';

            $httpBackend.when('POST', saveUrl, mappedItem).respond(201, response);
            saveService.createItem(scope, saveUrl, routePart);
            $httpBackend.flush();

            expect(flash.onRedirect).toHaveBeenCalledWith(response.Alert);
            expect(navigate.to).toHaveBeenCalledWith(redirectUrl);
            expect(rootScope.alert.Type).toEqual(response.Alert.Type);
        });

        it('should display error if there is any error saving item', function () {
            scope.item.Validation = {};
            var className = scope.item.ClassName;
            scope.validate = function(className, delegate) {
                delegate();
            };
            response = {
                Id: 3,
                Alert: {
                    Type: 'danger',
                    Text: 'Error'
                }
            };
            flash.isError.and.callFake(function () {
                return true;
            });
            flash.onEvent.and.callFake(function () {
                rootScope.alert = response.Alert;
            });
            var saveUrl = '/Clerks/Save';
            var routePart = 'clerk';

            $httpBackend.when('POST', saveUrl, mappedItem).respond(201, response);
            saveService.createItem(scope, saveUrl, routePart);
            $httpBackend.flush();

            expect(flash.isError).toHaveBeenCalledWith(response.Alert);
            expect(flash.onEvent).toHaveBeenCalledWith(response.Alert);
            expect(rootScope.alert.Type).toEqual(response.Alert.Type);
        });

        it('should not save the item if there is any validation error', function () {
            scope.item.Validation = {};
            var className = scope.item.ClassName;
            scope.validate = function(className, delegate) {
            };

            var saveUrl = '/Clerks/Save';
            var routePart = 'clerk';
            $httpBackend.when('POST', saveUrl, mappedItem).respond(201, response);
            saveService.createItem(scope, saveUrl, routePart);

            expect(rootScope.alert).toBeNull();
        });

        it('should save the item and redirect to edit page if there are no errors and no validation', function () {
            scope.item.Validation = undefined;
            response = {
                Id: 3,
                Alert: alert
            };
            flash.isError.and.callFake(function () {
                return false;
            });
            flash.onRedirect.and.callFake(function () {
                rootScope.alert = response.Alert;
            });
            var saveUrl = '/Clerks/Save';
            var routePart = 'clerk';
            var redirectUrl = '/' + routePart + '/' + response.Id + '/edit';

            $httpBackend.when('POST', saveUrl, mappedItem).respond(201, response);
            saveService.createItem(scope, saveUrl, routePart);
            $httpBackend.flush();

            expect(flash.onRedirect).toHaveBeenCalledWith(response.Alert);
            expect(navigate.to).toHaveBeenCalledWith(redirectUrl);
            expect(rootScope.alert.Type).toEqual(response.Alert.Type);
        });
    });
});

describe('editService.services.Repository.spec', function () {
    beforeEach(module('services.Http'));
    beforeEach(module('services.Repository'));

    var scope, $httpBackend, editService, editUrl, item, response, pageTitle, navigate, title;

    beforeEach(module('services.Data', function ($provide) {
        item = {
            Id: 5
        };

        title = jasmine.createSpyObj('title', ['set']);
        title.set.and.callFake(function () {
        });
        $provide.value('title', title);

        navigate = jasmine.createSpyObj('navigate', ['to', 'reload']);
        navigate.to.and.callFake(function () {
        });
        navigate.reload.and.callFake(function () {
        });
        $provide.value('navigate', navigate);
    }));

    beforeEach(inject(function (_editService_, $rootScope, _$httpBackend_) {
        scope = $rootScope.$new();
        $httpBackend = _$httpBackend_;
        editService = _editService_;
        response = item;
        editUrl = '/Clerk/' + item.Id + '/Edit/';
        pageTitle = 'Edit Clerk';
    }));

    afterEach(function () {
        $httpBackend.verifyNoOutstandingExpectation();
        $httpBackend.verifyNoOutstandingRequest();
    });

    describe('when asked to edit a item', function () {
        it('should show edit page', function () {
            $httpBackend.when('GET', editUrl).respond(201, response);
            editService.getItem(scope, editUrl, pageTitle);
            $httpBackend.flush();
            expect(scope.item).toEqual(item);
        });
    });

    describe('when asked to set the title', function () {
        it('should set the title and action', function () {
            $httpBackend.when('GET', editUrl).respond(201, response);
            editService.getItem(scope, editUrl, pageTitle);
            $httpBackend.flush();
            expect(title.set).toHaveBeenCalledWith(pageTitle);
        });
    });

    describe('when asked to navigate to an item page', function () {
        it('should navigate if the user has permission to edit the item', function () {
            editService.navigateToItem(editUrl, true);
            expect(navigate.to).toHaveBeenCalledWith(editUrl);
        });

        it('should not navigate if the user does  not have permission to edit the item', function () {
            editService.navigateToItem(editUrl, false);
            expect(navigate.to).not.toHaveBeenCalledWith(editUrl);
        });
    });
});

describe('listService.services.Repository.spec', function () {
    beforeEach(module('services.Http'));
    beforeEach(module('services.Repository'));

    var scope, $httpBackend, listService, listUrl, items, response, pageTitle, title, errorLogger;

    beforeEach(module('services.Data', function ($provide) {
        title = jasmine.createSpyObj('title', ['set']);
        errorLogger = jasmine.createSpyObj('errorLogger', ['log']);
        title.set.and.callFake(function () {
        });
        $provide.value('title', title);
        $provide.value('errorLogger', errorLogger);

    }));

    beforeEach(inject(function (_listService_, $rootScope, _$httpBackend_, _title_, _errorLogger_) {
        scope = $rootScope.$new();
        $httpBackend = _$httpBackend_;
        title = _title_;
        errorLogger = _errorLogger_;
        listService = _listService_;
        items = [
            {
                Id: 1,
                Name: 'John Doe'
            },
            {
                Id: 2,
                Name: 'James'
            },
            {
                Id: 3,
                Name: 'Bob'
            }
        ];
        response = {
            Items: items
        };
        listUrl = '/Clerk/List';
        pageTitle = 'Clerk List';
    }));

    afterEach(function () {
        $httpBackend.verifyNoOutstandingExpectation();
        $httpBackend.verifyNoOutstandingRequest();
    });

    describe('when asked to list all items', function () {
        it('should show list page', function () {
            $httpBackend.when('GET', listUrl).respond(201, response);
            listService.getItems(scope, listUrl, pageTitle);
            $httpBackend.flush();
            expect(scope.items).toEqual(items);
        });
    });

    describe('when asked to set the title', function () {
        it('should set the title and action', function () {
            $httpBackend.when('GET', listUrl).respond(201, response);
            listService.getItems(scope, listUrl, pageTitle);
            $httpBackend.flush();
            expect(title.set).toHaveBeenCalledWith(pageTitle);
        });
    });

    describe('when asked to search for an item', function () {
        it('should return true for a matching search', function () {
            scope.searchTerm = 'James';
            var searchResults = listService.searchItem(scope, items[1]);
            expect(searchResults).toBeTruthy();
        });
        it('should return false for a matching search', function () {
            scope.searchTerm = 'Bob';
            var searchResults = listService.searchItem(scope, items[1]);
            expect(searchResults).toBeFalsy();
        });
    });
});