class TeacherForm
  include ActiveModel::Model
  include ActiveModel::Attributes

  # Untyped on purpose: values are validated as received, then converted in #to_h.
  attribute :name
  attribute :house_id

  validates :name, presence: true
  validates :house_id, numericality: { only_integer: true }
  validate :name_must_be_a_string

  # @return [Hash] sanitized attributes for the repository
  def to_h
    { name: name.strip, house_id: Integer(house_id.to_s, 10) }
  end

  private

  def name_must_be_a_string
    errors.add(:name, "must be a string") unless name.nil? || name.is_a?(String)
  end
end
