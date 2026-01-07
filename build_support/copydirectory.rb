$LOAD_PATH.unshift(File.dirname(__FILE__))
require 'FileUtils'
require 'mvbahelper.rb'

class CopyDir
	include Albacore::Task
	include MvbaHelper
    
	attr_accessor :src, :dest, :exclude, :delete_dest
	
	def initialize
		@exclude = []
	end
	
	def execute
		delete_dir @dest if @delete_dest && File.directory?(@dest)
		copydir(@src, @dest)
	end	
		
	def copydir(source, destination)		
		FileUtils.mkdir destination unless File.exists? destination

		Dir.foreach(source) do |file|
			next if exclude?(@exclude, file)
			next if file == "." || file == ".."
			
			source_file = "#{source}/#{file}"
			destination_file = "#{destination}/#{file}"
			
			if File.directory?(source_file)
				copydir source_file, destination_file
			else
				FileUtils.copy source_file, destination_file
			end
		end
	end
end