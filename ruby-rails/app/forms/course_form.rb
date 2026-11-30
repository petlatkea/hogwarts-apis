class CourseForm
  include ActiveModel::Model
  include ActiveModel::Attributes

  attribute :name
  attribute :school_year
  attribute :teacher_id

  validates :name, presence: true
  validates :school_year, numericality: { only_integer: true, greater_than_or_equal_to: 1, less_than_or_equal_to: 7 }
  validates :teacher_id, numericality: { only_integer: true }
  validate :name_must_be_a_string

  def to_h
    {
      name: name.strip,
      school_year: Integer(school_year.to_s, 10),
      teacher_id: Integer(teacher_id.to_s, 10)
    }
  end

  private

  def name_must_be_a_string
    errors.add(:name, "must be a string") unless name.nil? || name.is_a?(String)
  end
end
