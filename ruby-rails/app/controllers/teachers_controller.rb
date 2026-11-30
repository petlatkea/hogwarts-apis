class TeachersController < ApplicationController
  def index
    render_json TeacherRepository.find_all
  end

  def show
    id = id_param
    render_json TeacherRepository.find(id) || raise(ResourceNotFound.for("Teacher", id))
  end

  def create
    form = TeacherForm.new(request_attributes)
    form.validate!

    teacher = TeacherRepository.create(form.to_h)
    render_json teacher, status: :created, location: "/api/teachers/#{teacher[:id]}"
  end

  def update
    id = id_param
    form = TeacherForm.new(request_attributes)
    form.validate!

    render_json TeacherRepository.update(id, form.to_h) || raise(ResourceNotFound.for("Teacher", id))
  end

  def destroy
    id = id_param
    raise ResourceNotFound.for("Teacher", id) unless TeacherRepository.delete(id)

    head :no_content
  end

  private

  def request_attributes
    params.permit(:name, :houseId).to_h.transform_keys(&:underscore)
  end
end
