module.exports = function(config){
    config.set({

        basePath : '../',

        files : [
            '../SuitSystem.Web/app/vendor/lib/jquery-2.2.4.js',
            '../SuitSystem.Web/app/vendor/underscore.js',
            '../SuitSystem.Web/app/vendor/lib/angular.js',
            '../SuitSystem.Web/app/vendor/lib/angular-route.js',
            'angularTests/angular-mocks.js',
            '../SuitSystem.Web/app/register.js',
            '../SuitSystem.Web/app/services/*.js',
            '../SuitSystem.Web/app/directives/*.js',
            '../SuitSystem.Web/app/directives/core/*.js',
            '../SuitSystem.Web/app/directives/partials/*.html',
            '../SuitSystem.Web/app/directives/core/partials/*.html',
            '../SuitSystem.Web/app/ctrls/*.js',
            '../SuitSystem.Web/app/partials/*.html',
            'angularTests/**/*.js'
        ],

        preprocessors: {
            'app/directives/partials/*.html' : 'ng-html2js',
            'app/partials/*.html' : 'ng-html2js'
        },

        ngHtml2JsPreprocessor: {
            stripPrefix: 'app/'
        },

        autoWatch : true,
        //singleRun: true,

        frameworks: ['jasmine'],

        browsers : ['PhantomJS'],

        plugins : [
            // 'karma-chrome-launcher',
            // 'karma-firefox-launcher',
            'karma-jasmine',
            'karma-phantomjs-launcher',
            'karma-ng-html2js-preprocessor',
            'karma-junit-reporter'
        ],

        junitReporter : {
            outputFile: 'test_out/unit.xml',
            suite: 'unit'
        }

    });
};