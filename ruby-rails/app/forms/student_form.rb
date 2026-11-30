class StudentForm
  include ActiveModel::Model
  include ActiveModel::Attributes

  attribute :name
  attribute :house_id
  attribute :school_year

  validates :name, presence: true
  validates :house_id, numericality: { only_integer: true }
  validates :school_year, numericality: { only_integer: true, greater_than_or_equal_to: 1, less_than_or_equal_to: 7 }
  validate :name_must_be_a_string

  def to_h
    {
      name: name.strip,
      house_id: Integer(house_id.to_s, 10),
      school_year: Integer(school_year.to_s, 10)
    }
  end

  private

  def name_must_be_a_string
    errors.add(:name, "must be a string") unless name.nil? || name.is_a?(String)
  end
end
