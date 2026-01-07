const path = require('path');

module.exports = {
    mode: 'development',    
	entry: {
		main: "./src/SuitSystem.Web/app/ctrls/*.js"
	},
	output: {
		filename: "[name].[contentHash].bundle.js",
		path: path.resolve(__dirname, "./src/SuitSystem.Web/app/")
	}
};