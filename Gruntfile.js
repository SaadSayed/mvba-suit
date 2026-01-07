module.exports = function (grunt) {

    grunt.initConfig({
        pkg: grunt.file.readJSON('package.json'),
		clean: ['src/SuitSystem.Web/app/css/vendor/lib.min.css', 'src/SuitSystem.Web/app/css/mvba.min.css'],		
		csslint: {
            files: ['src/SuitSystem.Web/app/css/bootstrap_overrides.css', 'src/SuitSystem.Web/app/css/layout.css', 'src/SuitSystem.Web/app/css/angular_layout.css'],
            options: {
            }
        },
		cssmin: {			
			combine: {
				files: {					
					'src/SuitSystem.Web/app/css/vendor/lib.min.css': ['src/SuitSystem.Web/app/css/vendor/*.css'],
					'src/SuitSystem.Web/app/css/mvba.min.css': ['src/SuitSystem.Web/app/css/*.css']
				}
			}
		},
        jshint: {
            files: ['src/SuitSystem.Web/app/ctrls/*.js', 'src/SuitSystem.Web/app/directives/*.js', 'src/SuitSystem.Web/app/directives/documentGeneration/*.js', 'src/SuitSystem.Web/app/directives/core/*.js', 'src/SuitSystem.Web/app/services/*.js'],
            options: {
                // options here to override JSHint defaults
                globals: {
                    jQuery: true,
                    console: true,
                    module: true,
                    document: true
                }
            }
        },
		concat: {
            options: {
                separator: ';'
            },
            lib: {
                src: ['src/SuitSystem.Web/app/vendor/lib/bootstrap.js', 'src/SuitSystem.Web/app/vendor/lib/underscore.js', 'src/SuitSystem.Web/app/vendor/lib/jquery-ui-1.11.custom.js'],
                dest: 'src/SuitSystem.Web/app/vendor/lib/lib.js'
            },
            vendor: {
                src: ['src/SuitSystem.Web/app/vendor/angular-multi-select.js', 'src/SuitSystem.Web/app/vendor/bootstrap-datepicker.js', 'src/SuitSystem.Web/app/vendor/mask.js', 'src/SuitSystem.Web/app/vendor/moment.js', 'src/SuitSystem.Web/app/vendor/typeahead.bundle.js'],
                dest: 'src/SuitSystem.Web/app/vendor/vendor.js'
            }
        },
        uglify: {            
            service: {
                files: {
					'src/SuitSystem.Web/app/vendor/lib/lib.min.js': 'src/SuitSystem.Web/app/vendor/lib/lib.js',
					'src/SuitSystem.Web/app/vendor/vendor.min.js': 'src/SuitSystem.Web/app/vendor/vendor.js'
                }
            }
        },
		karma: {
            unit: {
                configFile: 'src/SuitSystem.Web.QUnit.Tests/angularTests/conf.js',
				singleRun: true,
				browsers: ['PhantomJS'],
				logLevel: 'ERROR'
            }
        }
    });

	grunt.loadNpmTasks('grunt-contrib-clean');
    grunt.loadNpmTasks('grunt-contrib-csslint');
    grunt.loadNpmTasks('grunt-contrib-jshint');	
	grunt.loadNpmTasks('grunt-contrib-cssmin');	
	grunt.loadNpmTasks('grunt-contrib-concat');
	grunt.loadNpmTasks('grunt-contrib-uglify');
	grunt.loadNpmTasks('grunt-karma');
	
    grunt.registerTask('default', ['clean', 'cssmin']);
    grunt.registerTask('jasmine', ['karma']);
};