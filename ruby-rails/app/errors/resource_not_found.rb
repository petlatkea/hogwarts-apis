class ResourceNotFound < StandardError
  def self.for(resource, id)
    new("#{resource} with id #{id} not found")
  end
end
