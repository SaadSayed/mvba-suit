'use strict';

describe('system.validations.spec', function () {
    var rules;

    beforeEach(function () {
        rules = {
            IsRequired: false,
            MaxLength: null
        };
    });

    describe('when a field is required', function () {
        it('should return an error message if the value is null', function () {
            rules.IsRequired = true;
            var name = 'name';
            var value = '';
            var message = system.validations.checkRules(rules, name, value);
            expect(message).toEqual('Name is required.');
        });

        it('should return an empty message if the value is not null', function () {
            rules.IsRequired = true;
            var name = 'name';
            var value = 'John';
            var message = system.validations.checkRules(rules, name, value);
            expect(message).toEqual('');
        });
    });

    describe('when the max length is given for the field', function () {
        it('should return an error message if the value is more than max length', function () {
            rules.MaxLength = 2;
            var name = 'name';
            var value = 'John';
            var message = system.validations.checkRules(rules, name, value);
            expect(message).toEqual('Name is longer than 2 chars.');
        });

        it('should return an error message if the value is less than or equal to max length', function () {
            rules.MaxLength = 4;
            var name = 'name';
            var value = 'John';
            var message = system.validations.checkRules(rules, name, value);
            expect(message).toEqual('');
        });
    });
});
