class ErrorsController < ApplicationController
  def not_found
    render_problem(404, "No route matches #{request.method} #{request.path}")
  end
end
