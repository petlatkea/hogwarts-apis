class CoursesController < ApplicationController
  def index
    render_json CourseRepository.find_all
  end

  def show
    id = id_param
    render_json CourseRepository.find(id) || raise(ResourceNotFound.for("Course", id))
  end

  def create
    form = CourseForm.new(request_attributes)
    form.validate!

    course = CourseRepository.create(form.to_h)
    render_json course, status: :created, location: "/api/courses/#{course[:id]}"
  end

  def update
    id = id_param
    form = CourseForm.new(request_attributes)
    form.validate!

    render_json CourseRepository.update(id, form.to_h) || raise(ResourceNotFound.for("Course", id))
  end

  def destroy
    id = id_param
    raise ResourceNotFound.for("Course", id) unless CourseRepository.delete(id)

    head :no_content
  end

  # PUT /api/courses/:id/students/:student_id (idempotent)
  def add_student
    course_id = id_param
    student_id = id_param(:student_id)

    raise ResourceNotFound.for("Course", course_id) unless CourseRepository.exists?(course_id)
    raise ResourceNotFound.for("Student", student_id) unless StudentRepository.exists?(student_id)

    CourseRepository.add_student(course_id, student_id)
    head :no_content
  end

  # DELETE /api/courses/:id/students/:student_id
  def remove_student
    course_id = id_param
    student_id = id_param(:student_id)

    unless CourseRepository.remove_student(course_id, student_id)
      raise ResourceNotFound, "Student #{student_id} is not enrolled in course #{course_id}"
    end

    head :no_content
  end

  private

  def request_attributes
    params.permit(:name, :schoolYear, :teacherId).to_h.transform_keys(&:underscore)
  end
end
