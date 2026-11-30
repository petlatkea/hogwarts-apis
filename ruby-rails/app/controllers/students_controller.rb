class StudentsController < ApplicationController
  def index
    render_json StudentRepository.find_all
  end

  def show
    id = id_param
    render_json StudentRepository.find(id) || raise(ResourceNotFound.for("Student", id))
  end

  def create
    form = StudentForm.new(request_attributes)
    form.validate!

    student = StudentRepository.create(form.to_h)
    render_json student, status: :created, location: "/api/students/#{student[:id]}"
  end

  def update
    id = id_param
    form = StudentForm.new(request_attributes)
    form.validate!

    render_json StudentRepository.update(id, form.to_h) || raise(ResourceNotFound.for("Student", id))
  end

  def destroy
    id = id_param
    raise ResourceNotFound.for("Student", id) unless StudentRepository.delete(id)

    head :no_content
  end

  private

  def request_attributes
    params.permit(:name, :houseId, :schoolYear).to_h.transform_keys(&:underscore)
  end
end
