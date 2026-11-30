require_relative "boot"

# Only the frameworks this API needs (no mailer, storage, views, ...).
require "rails"
require "active_model/railtie"
require "active_job/railtie"
require "active_record/railtie" # connection pool, database.yml, error translation; no models are used
require "action_controller/railtie"

Bundler.require(*Rails.groups)

# Load the shared .env from the repository root, then an optional project-local one.
# Dotenv never overrides variables that are already set, so the precedence is:
# real environment variables > ../.env > ./.env.
# This must run before database.yml is read.
Dotenv.load(
  File.expand_path("../../.env", __dir__),
  File.expand_path("../.env", __dir__)
)

module HogwartsApi
  class Application < Rails::Application
    config.load_defaults 8.0

    config.api_only = true

    # Autoload lib/ (it holds the Db helper).
    config.autoload_lib(ignore: %w[assets tasks])
  end
end
