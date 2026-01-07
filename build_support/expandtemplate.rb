require 'erb'

class ExpandTemplate
  module GetBinding
    def get_binding
      binding
    end
  end

  include Albacore::Task

  attr_accessor :template, :output
  attr_hash :settings

  def execute
    expand_template
  end

  def expand_template
    template_file = File.read @template

    vars = OpenStruct.new(@settings)
    vars.extend GetBinding
    vars_binding = vars.get_binding

    erb = ERB.new template_file
    output_file = erb.result(vars_binding)

    File.open(@output, "w") do |file|
      puts "Generating #{file.path}"
      file.write(output_file)
    end
  end
end

