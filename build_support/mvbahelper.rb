module MvbaHelper
	def exclude?(exclude_files, file)
		exclude_files.each do |s|
			if file.match(/#{s}/i)
				return true
			end
		end
		return false
	end
	
	def get_most_recent_file(path, matching)
		puts "get_most_recent_file - path: #{path}"
		puts "get_most_recent_file - matching: #{matching}"
		entries = Dir[File.join(path,matching)]
					.sort { |file1,file2| File.ctime(file1) <=> File.ctime(file2) }
		return nil unless entries.any?
		return File.basename(entries.last)		
	end

	def get_most_recent_file_date(path, matching)
		@file = get_most_recent_file(path, matching)
		return nil if @file == nil
		return File.mtime("#{path}/#{@file}")
	end	
		
	def get_test_assembly_path(path, assembly)
		"#{path}/#{assembly}.dll".tr("/","\\")
	end
		
	def get_nunit	
		return "tools/NUnit/nunit-console.exe"
	end
	
	def get_nunit_doublecheck
		return "tools/NUnitDoubleCheck/Scooter.Console.exe"
	end
	
	def unzip(file, dest)
		unzip = Unzip.new
		unzip.destination = dest		
		unzip.file = file
		unzip.force = true
		unzip.execute
	end
	
	def run_tests(assemblies)
		nunit = NUnitTestRunner.new
		nunit.command = get_nunit
		nunit.assemblies assemblies
		nunit.execute
	end

	def waitfor(&block)
		checks = 0
		until block.call || checks >10 
			sleep 0.5
			checks += 1
		end
		raise 'waitfor timeout expired' if checks > 10
	end

	def delete_dir(dir)	
		FileUtils.rm_rf dir if Dir.exists?(dir)
		waitfor {!Dir.exists?(dir)}
	end
end