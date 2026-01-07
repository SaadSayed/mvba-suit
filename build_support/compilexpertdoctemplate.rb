class CompileXpertdocTemplate
	include Albacore::Task
	
	attr_accessor :output_directory, :template_directory
	
	def execute
		compile_xpertdoc_template
	end
	
	def compile_xpertdoc_template
		@templates = Dir.entries(template_directory).grep(/\.docx$/).grep(/^[^~$]/)
		@xdcmd = 'C:\Program Files\Xpertdoc Technologies Inc\Xpertdoc Designer\xdcmd.exe'
		if !File.exists?(@xdcmd) then
			@xdcmd = 'C:\Program Files (x86)\Xpertdoc Technologies Inc\Xpertdoc Designer\xdcmd.exe'
		end
		@xpertdoclicenseInfo = '"Production" "MVBA LAW" "SS61C-31N36-6H1J6-8WA56-DNR61"'
  
		@templates.each do |template|
			success = false
			count = 0
			loop do
				begin
					sh "\"#{@xdcmd}\" /Action Compile /TemplateFile \"#{@template_directory}\\#{template}\" /OutputPath \"#{@output_directory}\"  /LicenseInfo #{@xpertdoclicenseInfo}"
				rescue
					sleep(2)
					count += 1
				else
					success = true
					break
				end
				break if success or count == 4
			end
			if !success
				raise "Failed to compile #{template} 3 times"
			end
		end
	end	
end