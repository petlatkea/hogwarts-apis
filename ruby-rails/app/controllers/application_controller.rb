class ApplicationController < ActionController::API
  include ErrorHandling

  # The JSON body is read as-is (camelCase keys); no automatic wrapping under a resource key.
  wrap_parameters false

  private

  # Repositories return snake_case hashes; the API contract is camelCase.
  def render_json(payload, **options)
    render json: camelize_keys(payload), **options
  end

  def camelize_keys(value)
    case value
    when Hash then value.to_h { |key, nested| [ key.to_s.camelize(:lower), camelize_keys(nested) ] }
    when Array then value.map { |nested| camelize_keys(nested) }
    else value
    end
  end

  # Path ids must be integers; anything else is a 400.
  def id_param(key = :id)
    Integer(params.fetch(key).to_s, 10)
  rescue ArgumentError, KeyError
    raise ActionController::BadRequest, "#{key} must be an integer"
  end
end
