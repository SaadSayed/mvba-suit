$LOAD_PATH.unshift(File.dirname(__FILE__))
require 'mvbahelper.rb'
require 'FileUtils'

class Deploy
	include Albacore::Task
	include MvbaHelper
    
	attr_accessor :website_base, :website_dir, :processor_dir, :tests_dir, :dist_directory, :web_dist, :service_dists, :tests_dist, :messages_dist, :messages_dir, :env, :database_build_type, :url, :rebuild_dir, :update_dir, :rebuild_dist, :update_dist, :deploy_tests, :mp_only
	
	def initialize
		@service_dists = []
		@iis = "w3svc"
		@mp_only = 'false'
	end
	
	def execute
		deploy
	end
	
	def deploy
		puts "Deploying #{@web_dist} from #{@dist_directory}"
		
		if @mp_only == 'false'
			# stop iis
			manage(@iis, 'stop')
			
			puts @database_build_type
			if (@database_build_type != "rebuild")
				if File.directory? "#{@messages_dir}"
					puts "Message directory: #{@messages_dir}"
					puts "Waiting for all the messages to be processed before stopping the service"		
					while(Dir["#{@messages_dir}/*.request"].count > 0) 
						sleep(2)
						puts "#{Dir["#{@messages_dir}/*.request"].count}"
					end	
				end
			end
		end
		
		# stop services
		manage_windows_services(@service_dists, 'stop')

		if @mp_only == 'false'
			# deploy website	
			puts "website_base: #{@website_base}"
			puts "website_dir: #{@website_dir}"
			puts "dist_directory: #{@dist_directory}"
			puts "web_dist: #{@web_dist}"
			deploy_app File.join(@website_base,@website_dir), File.join(@dist_directory,@web_dist)
		end
		
		# deploy services
		@service_dists.each do |svc_name, svc_dist|
			puts "Deploying service #{svc_dist[:dist]}"
			servicePath = File.join(@website_base,svc_dist[:dir])
			puts "servicePath: #{servicePath}"
			puts "dist directory: #{@dist_directory}"
			puts "dist archive: #{svc_dist[:dist]}"
			distPath = File.join(@dist_directory,svc_dist[:dist])
			deploy_app servicePath, distPath
		end		

		# deploy tests if required
		if @deploy_tests == 'true'
			puts "Deploying #{@tests_dist}"
			puts "cleaning #{File.join(@website_base,@tests_dir)}"  unless !Dir.exists? File.join(@website_base,@tests_dir)
			FileUtils.rm_rf File.join(@website_base,@tests_dir) unless !Dir.exists? File.join(@website_base,@tests_dir)
			Dir.mkdir(File.join(@website_base,@tests_dir)) unless Dir.exists? File.join(@website_base,@tests_dir)
			
			deploy_app File.join(@website_base,@tests_dir), File.join(@dist_directory,@tests_dist)
		end
		
		if @mp_only == 'false'
			#deploy tests, messages and rebuild database
			if (@database_build_type == "rebuild")
				# deploy rebuild
				puts "Deploying #{@rebuild_dist}"
				deploy_app File.join(@website_base,@rebuild_dir), File.join(@dist_directory,@rebuild_dist)

				puts "Rebuilding Database"
				run_tests File.join(@website_base,@rebuild_dir,"#{@rebuild_dir}.dll")
				
				# deploy messages
				puts "Deploying #{@messages_dist}"
				Dir.mkdir(@messages_dir) unless Dir.exists?(@messages_dir)
				unzip(File.join(@website_base,@rebuild_dir,@messages_dist), @messages_dir)
			end

			if @update_dir != nil
				if File.directory? File.join(@website_base,@update_dir,"UpdateScripts")
					puts "Deleting #{File.join(@website_base,@update_dir,"UpdateScripts")}"
					delete_dir(File.join(@website_base,@update_dir,"UpdateScripts"))
				end
			
				# deploy update
				puts "Deploying #{@update_dist}"
				
				deploy_app File.join(@website_base,@update_dir), File.join(@dist_directory,@update_dist)
				puts "Updating Database"
				run_tests File.join(@website_base,@update_dir,"#{@update_dir}.dll")
			end
		end
		
		# start services
		manage_windows_services(@service_dists, 'start')	

		if @mp_only == 'false'
			# start iis
			manage(@iis, 'start')
		end
	end
	
	def deploy_app(working_dir, zip_file)
		Dir.mkdir(working_dir) unless Dir.exists?(working_dir)		
		FileUtils.rm_rf File.join(working_dir,"bin") unless !Dir.exists? File.join(working_dir,"bin")
		FileUtils.rm_rf File.join(working_dir,"Content") unless !Dir.exists? File.join(working_dir,"Content")
		FileUtils.rm_rf File.join(working_dir,"DatabaseScripts") unless !Dir.exists? File.join(working_dir,"DatabaseScripts")
		FileUtils.rm_rf File.join(working_dir,"Views") unless !Dir.exists? File.join(working_dir,"Views")
		# unzip the files to working directory
		unzip(zip_file, working_dir)
		puts "environment is #{@env}"
		t = Dir.entries(working_dir).grep(/\.config/)
		puts "found #{t.length()} .config files in #{working_dir}"
		t.each do |n|
			puts "\t#{n}"
		end
		while (Dir.entries(working_dir).grep(/\.config\.#{@env}$/i).count > 0)
			config_with_env = Dir.entries(working_dir).grep(/\.config\.#{@env}$/i).first
			config = File.basename(config_with_env, ".#{@env}")
			puts "replacing #{File.join(working_dir,config)} with #{File.join(working_dir,config_with_env)}" 
			FileUtils.mv File.join(working_dir,config_with_env), File.join(working_dir,config)
		end
	end
	
	def manage(service, action)
        return if (action == 'stop' && (`sc query #{service}`=~ /.*STOPPED*/) != nil)
        sh "tools/PsTools/PsService64.exe -accepteula #{action} #{service}"            
	end
	
	def manage_windows_service(service_name, action, exe)
		if (action == 'start' && (`sc query #{service_name}`=~ /.*does not exist.*/))
			puts "installing #{File.join(@website_base,exe)}"
			sh "#{File.join(@website_base,exe)} install" unless (exe == nil)
			begin
				manage(service_name, action)
			rescue
				puts "trying again"
				manage(service_name, action)
			end
		end		
		if (action == 'stop' && (`sc query #{service_name}`!~ /.*does not exist.*/))
			puts "uninstalling #{File.join(@website_base,exe)}"
			sh "#{File.join(@website_base,exe)} uninstall" unless (exe == nil)			
		end
	end
	
	def manage_windows_services(services, action)
		services.each do |svc_name, svc_dist|
			puts "service dir: #{svc_dist[:dir]}"
			puts "service exe: #{svc_dist[:exe]}"
			servicePath = File.join(svc_dist[:dir],svc_dist[:exe])
			puts "servicePath: #{servicePath}"
			if File.exists? File.join(@website_base,servicePath)
				manage_windows_service(svc_name, action, servicePath)
			else
				puts "servicePath doesn't exist!"
			end
		end
	end
end