# Renders every error as RFC 9457 problem+json, matching the other backends.
module ErrorHandling
  extend ActiveSupport::Concern

  FOREIGN_KEY_DETAIL = "The operation violates a database constraint (a referenced entity does not exist, " \
                       "or the entity is still in use).".freeze

  included do
    # Handlers declared later take precedence, so the catch-all comes first.
    rescue_from StandardError, with: :render_internal_error
    rescue_from ActiveRecord::InvalidForeignKey, with: :render_conflict
    rescue_from ActionController::BadRequest,
                ActionController::ParameterMissing,
                ActionDispatch::Http::Parameters::ParseError, with: :render_bad_request
    rescue_from ActiveModel::ValidationError, with: :render_validation_error
    rescue_from ResourceNotFound, with: :render_not_found
  end

  private

  def render_problem(status, detail = nil)
    code = Rack::Utils.status_code(status)
    body = { type: "about:blank", title: Rack::Utils::HTTP_STATUS_CODES[code], status: code }
    body[:detail] = detail if detail.present?
    body[:instance] = request.path

    render json: body, status: code, content_type: "application/problem+json"
  end

  def render_not_found(error)
    render_problem(404, error.message)
  end

  def render_bad_request(error)
    render_problem(400, error.message)
  end

  # Rails' convention is 422; the shared API contract says 400.
  def render_validation_error(error)
    render_problem(400, error.model.errors.full_messages.join("; "))
  end

  def render_conflict(_error)
    render_problem(409, FOREIGN_KEY_DETAIL)
  end

  def render_internal_error(error)
    logger.error(error.full_message)
    render_problem(500)
  end
end
