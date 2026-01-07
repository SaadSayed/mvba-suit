var system = {};

system.utilities = {
    isUndefinedOrNull: function (val) {
        return angular.isUndefined(val) || val === null;
    },
    isUndefinedOrNullOrEmpty: function (val) {
        return angular.isUndefined(val) || val === null || val === '';
    },
    isNotUndefinedOrNullOrEmpty: function (val) {
        return !(angular.isUndefined(val) || val === null || val === '');
    },
    isNumber: function(num) {
        return !isNaN(num);
    },
    cleanArray: function (arr) {
        var newArray = new Array();
        for (var i = 0; i < arr.length; i++) {
            if (!system.utilities.isUndefinedOrNullOrEmpty(arr[i])) {
                newArray.push(arr[i]);
            }
        }
        return newArray;
    },
    contains: function (originalString, subString) {
        return originalString.indexOf(subString) > -1;
    },
    isInArray: function (array, value) {
        return array.indexOf(value) > -1;
    },
    checkInputForSpecialCharacters: function (value) {
        var list = ['\\', '/', ':', '*', '?', '"', '<', '>', '|', '.', '%'];
        var hasAny = false;
        for (var i = 0; i < list.length; i++) {
            if (value.indexOf(list[i]) >= 0) {
                hasAny = true;
            }
        }
        return hasAny;
    },
    getErrorAlert: function (message) {
        return {
            Type: 'danger',
            Text: message
        };
    },
    isDate: function(date) {
        return !isNaN(new Date(date));
    },
    formatDate: function(date) {
        return ('0' + (date.getMonth()+1)).slice(-2) + '/'
        + ('0' + date.getDate()).slice(-2) + '/'
        + date.getFullYear();
    },
    parseDate: function(date) {
        // date format from c#: /Date(1422485933000)/
        var self = this;
        if (self.isUndefinedOrNullOrEmpty(date)) {
            return date;
        }
        if (date.startsWith("Date")) {
            return new Date(parseInt(date.substr(6)));
        }
        return new Date(date);
    },
    validateDate: function(dateElement, item) {
        var self = this;
        if (self.isUndefinedOrNullOrEmpty(item)) {
            return false;
        }
        if (moment(item, 'MM/DD/YYYY', true).format() === 'Invalid date' && moment(item, 'M/D/YYYY', true).format() === 'Invalid date') {
            dateElement.addClass('has-error');
            return false;
        } else {
            var date = new Date(item);
            if (isNaN(date.valueOf()) || date.getFullYear() < 1939) {
                dateElement.addClass('has-error');
                return false;
            } else {
                if (dateElement.hasClass('has-error')) {
                    dateElement.removeClass('has-error');
                }
                return true;
            }
        }
    },
    getCurrentDate: function() {
        var date = new Date();

        var day = date.getDate();
        if (day < 10) {
            day = '0' + day;
        }
        var month = date.getMonth() + 1;
        if (month < 10) {
            month = '0' + month;
        }
        return month + '/' + day + '/' + date.getFullYear();
    },
    getDiffFromCurrentDate: function(date) {
        var self = this;
        var diff = new Date(self.getCurrentDate()) - new Date(date);
        return diff/(1000*60*60*24);
    },
    isInValidYear: function(year) {
        if (system.utilities.isUndefinedOrNullOrEmpty(year)) {
            return true;
        }
        if (year.length !== 4) {
            return true;
        }
        if (isNaN(year)) {
            return true;
        }
        return year < 1939;
    },
    isSuccess: function(alert) {
        return alert.Type === 'success';
    },
    swapArrayElements: function(arr, i, j) {
        var temp = arr[i];
        arr[i] = arr[j];
        arr[j] = temp;
    },
    parse_line_breaks: function (text) {
        return text.replace(/\r\n/g, "<br/>");
    },
    resetProcessing: function(scope) {
        scope.$broadcast('close-spinner');
    },
    parseNumber: function(number) {
        if (system.utilities.isUndefinedOrNullOrEmpty(number)) {
            number = 0;
        }
        var value = number.toString().replace(/,/g,'');
        return parseFloat(value);
    },
    parseSum: function(array) {
        var self = this;
        var sum = underscore.reduce(array, function(memo, num){ return memo + self.parseNumber(num); }, 0);
        return sum;
    },
    trimLength: function(value) {
        if (system.utilities.isUndefinedOrNullOrEmpty(value)) {
            return value;
        }
        if (value.length < 30) {
            return value;
        }
        return value.substring(0, 29) + ' ...';
    },
    parseIntValue: function(val) {
        return parseInt(val, 10);
    },
    closeModal: function(id) {
        var modalId = "#" + id;
        angular.element(modalId).modal('hide');
    },
    showModal: function(id) {
        var modalId = "#" + id;
        angular.element(modalId).modal('show');
    },
    splitCamelCaseString: function(value) {
        // https://stackoverflow.com/questions/4149276/javascript-camelcase-to-regular-form
        return value.replace(/([A-Z])/g, ' $1').replace(/^./, function(str){ return str.toUpperCase(); });
    },
    updateBandRows: function(length, jump) {
        var start = 0;
        var rem = length%jump;
        length = length - rem;

        var results = {
            rows: [],
            lastRow: 0,
            remaining: 0
        };

        while(start < length) {
            start = start + jump;
            results.rows.push(start);
        }

        if (rem > 0) {
            results.lastRow = start + jump;
            results.remaining = rem * -1;
        }
        return results;
    }
};

system.sortable = {
    getItemKeys: function(items) {
        var itemIds = [];
        angular.forEach(items, function (x) {
            itemIds.push(x.Key);
        });
        return itemIds;
    },
    getItemIds: function(items) {
        var itemIds = [];
        angular.forEach(items, function (x) {
            itemIds.push(x.Id);
        });
        return itemIds;
    },
    getItemControlNumbers: function(items) {
        var itemIds = [];
        angular.forEach(items, function (x) {
            itemIds.push(x.ControlNumber);
        });
        return itemIds;
    }
};

system.validations = {
    checkRules: function (rules, name, value) {
        if (rules.IsRequired && system.utilities.isUndefinedOrNullOrEmpty(value)) {
            return system.utilities.splitCamelCaseString(name) + ' is required.';
        }
        if (rules.MaxLength !== null && (system.utilities.isNotUndefinedOrNullOrEmpty(value) && value.length > rules.MaxLength)) {
            return system.utilities.splitCamelCaseString(name) + ' is longer than ' + rules.MaxLength + ' chars.';
        }
        if (rules.NumbersOnly && (system.utilities.isNotUndefinedOrNullOrEmpty(value) && isNaN(value))) {
            return system.utilities.splitCamelCaseString(name) + ' should be a valid number.';
        }
        if (system.utilities.isNotUndefinedOrNullOrEmpty(value) && system.utilities.isDate(value) && (rules.MaxDate !== null && value.getTime() > system.utilities.parseDate(rules.MaxDate).getTime())) {
            return system.utilities.splitCamelCaseString(name) + ' should be less than or equal to ' + rules.MaxDate + '.';
        }
        if (system.utilities.isNotUndefinedOrNullOrEmpty(value) && system.utilities.isDate(value) && (rules.MinDate !== null && value.getTime() > system.utilities.parseDate(rules.MinDate).getTime())) {
            return system.utilities.splitCamelCaseString(name) + ' should be more than or equal to ' + rules.MinDate + '.';
        }
        if (system.utilities.isNotUndefinedOrNullOrEmpty(value) && !isNaN(value) && (rules.MaxValue !== null && value > rules.MaxValue)) {
            return system.utilities.splitCamelCaseString(name) + ' should be less than or equal to ' + rules.MaxValue + '.';
        }
        if (system.utilities.isNotUndefinedOrNullOrEmpty(value) && !isNaN(value) && (rules.MinValue !== null && value < rules.MinValue)) {
            return system.utilities.splitCamelCaseString(name) + ' should be more than or equal to ' + rules.MinValue + '.';
        }
        return '';
    },
    initialize: function() {
        if (system.validations.form === undefined) {
            system.validations.update = 0;
            system.validations.form = {};
        }
    },
    add: function(className, propertyName, hasError, onSubmit) {
        this.initialize();
        system.validations.form[className+'_'+propertyName] = {
            propertyName: propertyName,
            className: className,
            hasError: hasError,
            onSubmit: onSubmit
        };
    },
    hasErrors: function() {
        var hasError = false;
        angular.forEach(system.validations.form, function(validation) {
            if (validation.hasError) {
                hasError = true;
                console.log(validation.propertyName+" has a validation error."); // don't remove this
            }
        });
        return hasError;
    }
};