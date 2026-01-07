'use strict';

describe('AddressCtrl.spec', function () {
    beforeEach(module('directives.iMPACT'));
    beforeEach(module('services.Data'));
    beforeEach(module('services.Http'));

    var scope, address, response, $httpBackend;

    beforeEach(function () {
        address = {
            Street: '700 Jefferson Street',
            City: 'Round Rock',
            Country: {
                SelectedValue: {
                    Key: null,
                    Value: null
                }
            },
            ZipCode: '78665',
            ZipPlus: '2413',
            State: {
                SelectedValue: {
                    Key: 'tx',
                    Value: 'Texas'
                },
                Values: [
                    {
                        Key: 'fl',
                        Value: 'Florida'
                    },
                    {
                        Key: 'tx',
                        Value: 'Texas'
                    }
                ]
            }
        };

        response = {
            Street: '700 Jefferson Way',
            City: 'Round Rock',
            Country: {
                SelectedValue: {
                    Key: null,
                    Value: null
                }
            },
            ZipCode: '78665',
            ZipPlus: '2413',
            State: {
                SelectedValue: {
                    Key: 'tx',
                    Value: 'Texas'
                },
                Values: [
                    {
                        Key: 'fl',
                        Value: 'Florida'
                    },
                    {
                        Key: 'tx',
                        Value: 'Texas'
                    }
                ]
            },
            Alert: {
                Type: 'success',
                Text: ''
            }
        };
    });

    beforeEach(inject(function ($controller, $rootScope, _$httpBackend_) {
        scope = $rootScope.$new();
        scope.address = address;
        scope.title = "";

        $httpBackend = _$httpBackend_;
        $controller('addressCtrl', {$scope: scope});
    }));

    afterEach(function () {
        $httpBackend.verifyNoOutstandingExpectation();
        $httpBackend.verifyNoOutstandingRequest();
    });

    describe('when asked to accumail address', function () {
        it('should accumail address if street and zip code is provided', function () {
            scope.address.AccumailedStreet = null;
            scope.address.City = null;
            scope.address.ZipPlus = null;
            scope.address.State = {
                SelectedValue: {
                    Key: null,
                    Value: null
                },
                Values: []
            };

            $httpBackend.when('POST', '/Address/AccumailAddress/').respond(201, response);
            scope.accumailAddress();
            $httpBackend.flush();

            expect(scope.address.AccumailedStreet).toEqual(response.Street);
            expect(scope.address.City).toEqual(response.City);
            expect(scope.address.ZipPlus).toEqual(response.ZipPlus);
            expect(scope.address.State.SelectedValue).toEqual(response.State.SelectedValue);
        });

        it('should accumail address if street city and state is provided', function () {
            scope.address.AccumailedStreet = null;
            scope.address.ZipCode = null;
            scope.address.ZipPlus = null;

            $httpBackend.when('POST', '/Address/AccumailAddress/').respond(201, response);
            scope.accumailAddress();
            $httpBackend.flush();

            expect(scope.address.AccumailedStreet).toEqual(response.Street);
            expect(scope.address.ZipCode).toEqual(response.ZipCode);
            expect(scope.address.ZipPlus).toEqual(response.ZipPlus);
        });

        it('should not accumail address if street is empty', function () {
            address.AccumailedStreet = null;
            address.Street = null;

            $httpBackend.when('POST', '/Address/AccumailAddress/').respond(201, response);
            scope.accumailAddress();

            expect(scope.address.AccumailedStreet).toBeNull();
            expect(scope.address.Street).toBeNull();
        });

        it('should set alert if it is unable to accumail the address', function () {
            address.AccumailedStreet = null;
            var alert = {
                Type: 'danger',
                Text: 'Unable to accumail the address. Please verify the address.'
            };
            response.Alert = alert;

            $httpBackend.when('POST', '/Address/AccumailAddress/').respond(201, response);
            scope.accumailAddress();
            $httpBackend.flush();

            expect(scope.alert.Type).toEqual(alert.Type);
            expect(scope.alert.Text).toEqual(alert.Text);
        });
    });

    describe('when asked to clear address', function () {
        it('should clear address model', function () {
            expect(scope.address.Street).not.toEqual('');
            expect(scope.address.City).not.toEqual('');
            expect(scope.address.State.SelectedValue).not.toEqual({
                Key: null,
                Value: 'Select'
            });
            expect(scope.address.ZipCode).not.toEqual('');
            expect(scope.address.ZipPlus).not.toEqual('');

            scope.clearAddress();

            expect(scope.address.Street).toEqual('');
            expect(scope.address.City).toEqual('');
            expect(scope.address.State.SelectedValue).toEqual({
                Key: null,
                Value: 'Select'
            });
            expect(scope.address.ZipCode).toEqual('');
            expect(scope.address.ZipPlus).toEqual('');
        });
    });

    describe('when asked to update Street', function () {
        it('should update street with accumailed street', function () {
            var accumailedStreet = '100 New Way';
            scope.address.AccumailedStreet = accumailedStreet;
            expect(scope.address.Street).not.toEqual(scope.address.AccumailedStreet);

            scope.updateStreet();

            expect(scope.address.Street).toEqual(accumailedStreet);
            expect(scope.address.AccumailedStreet).toBeNull();
        });
    });

    describe('when asked to check if it has accumailed street', function () {
        it('should return true if it has accumailed street', function () {
            scope.address.AccumailedStreet = '100 New Way';
            expect(scope.hasAccumailedStreet()).toBeTruthy();
        });

        it('should return false if it has no accumailed street', function () {
            scope.address.AccumailedStreet = null;
            expect(scope.hasAccumailedStreet()).toBeFalsy();
        });
    });
});

describe('AddressWithCountryCtrl.spec', function () {
    beforeEach(module('directives.iMPACT'));
    beforeEach(module('services.Data'));
    beforeEach(module('services.Http'));

    var scope, address, response, $httpBackend;

    beforeEach(function () {
        address = {
            Street: '700 Jefferson Street',
            City: 'Round Rock',
            CountyName: '',
            ZipCode: '78665',
            ZipPlus: '2413',
            State: {
                SelectedValue: {
                    Key: 'tx',
                    Value: 'Texas'
                },
                Values: [
                    {
                        Key: 'fl',
                        Value: 'Florida'
                    },
                    {
                        Key: 'tx',
                        Value: 'Texas'
                    }
                ]
            },
            Country: {
                SelectedValue: {
                    Key: 'us',
                    Value: 'US'
                },
                Values: [{
                    Key: 'us',
                    Value: 'US'
                }]
            }
        };

        response = {
            Street: '700 Jefferson Way',
            City: 'Round Rock',
            CountyName: 'Williamson',
            ZipCode: '78665',
            ZipPlus: '2413',
            State: {
                SelectedValue: {
                    Key: 'tx',
                    Value: 'Texas'
                },
                Values: [
                    {
                        Key: 'fl',
                        Value: 'Florida'
                    },
                    {
                        Key: 'tx',
                        Value: 'Texas'
                    }
                ]
            },
            Country: {
                SelectedValue: {
                    Key: null,
                    Value: null
                },
                Values: [{
                    Key: 'us',
                    Value: 'US'
                }]
            },
            Alert: {
                Type: 'success',
                Text: ''
            }
        };
    });

    beforeEach(inject(function ($controller, $rootScope, _$httpBackend_) {
        scope = $rootScope.$new();
        scope.address = address;
        scope.title = "";
        scope.showCountry = true;

        $httpBackend = _$httpBackend_;
        $controller('addressCtrl', {$scope: scope});
    }));

    afterEach(function () {
        $httpBackend.verifyNoOutstandingExpectation();
        $httpBackend.verifyNoOutstandingRequest();
    });

    describe('when asked to accumail address for an address outside US', function () {
        it('should not accumail address', function () {
            address.Country.SelectedValue = {
                Key: 'ca'
            };

            $httpBackend.when('POST', '/Address/AccumailAddress/').respond(201, response);
            scope.accumailAddress();

            expect(scope.address.AccumailedStreet).toBeUndefined();
        });
    });

    describe('when asked to accumail address for an address in US', function () {
        it('should accumail address if street and zip code is provided', function () {
            scope.address.AccumailedStreet = null;
            scope.address.City = null;
            scope.address.ZipPlus = null;
            scope.address.State.SelectedValue = {
                Key: null,
                Value: 'Select'
            };

            $httpBackend.when('POST', '/Address/AccumailAddress/').respond(201, response);
            scope.accumailAddress();
            $httpBackend.flush();

            expect(scope.address.AccumailedStreet).toEqual(response.Street);
            expect(scope.address.City).toEqual(response.City);
            expect(scope.address.ZipPlus).toEqual(response.ZipPlus);
            expect(scope.address.State.SelectedValue).toEqual(response.State.SelectedValue);
        });

        it('should accumail address if street city and state is provided', function () {
            scope.address.AccumailedStreet = null;
            scope.address.ZipCode = null;
            scope.address.ZipPlus = null;

            $httpBackend.when('POST', '/Address/AccumailAddress/').respond(201, response);
            scope.accumailAddress();
            $httpBackend.flush();

            expect(scope.address.AccumailedStreet).toEqual(response.Street);
            expect(scope.address.ZipCode).toEqual(response.ZipCode);
            expect(scope.address.ZipPlus).toEqual(response.ZipPlus);
        });

        it('should not accumail address if street is empty', function () {
            address.AccumailedStreet = null;
            address.Street = null;

            $httpBackend.when('POST', '/Address/AccumailAddress/').respond(201, response);
            scope.accumailAddress();

            expect(scope.address.AccumailedStreet).toBeNull();
            expect(scope.address.Street).toBeNull();
        });

        it('should set alert if it is unable to accumail the address', function () {
            address.AccumailedStreet = null;
            var alert = {
                Type: 'danger',
                Text: 'Unable to accumail the address. Please verify the address.'
            };
            response.Alert = alert;

            $httpBackend.when('POST', '/Address/AccumailAddress/').respond(201, response);
            scope.accumailAddress();
            $httpBackend.flush();

            expect(scope.alert.Type).toEqual(alert.Type);
            expect(scope.alert.Text).toEqual(alert.Text);
        });
    });

    describe('when asked to clear address', function () {
        it('should clear address model', function () {
            expect(scope.address.Street).not.toEqual('');
            expect(scope.address.City).not.toEqual('');
            expect(scope.address.CountyName).toEqual('');
            expect(scope.address.State.SelectedValue).not.toEqual({
                Key: null,
                Value: 'Select'
            });
            expect(scope.address.ZipCode).not.toEqual('');
            expect(scope.address.ZipPlus).not.toEqual('');

            scope.clearAddress();

            expect(scope.address.Street).toEqual('');
            expect(scope.address.City).toEqual('');
            expect(scope.address.CountyName).toEqual('');
            expect(scope.address.State.SelectedValue).toEqual({
                Key: null,
                Value: 'Select'
            });
            expect(scope.address.ZipCode).toEqual('');
            expect(scope.address.ZipPlus).toEqual('');
        });
    });
});
