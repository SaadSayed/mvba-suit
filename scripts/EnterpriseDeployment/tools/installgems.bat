@ECHO *** Updating Gem
@call gem update --system

@ECHO *** Updating Existing Gems
@call gem update

@ECHO *** Installing Rake
@call gem install rake

@ECHO *** Installing mechanize
@call gem install mechanize

@ECHO *** Installing RubyZip
@call gem install rubyzip