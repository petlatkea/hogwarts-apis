class HousesController < ApplicationController
  def index
    render_json HouseRepository.find_all
  end

  def show
    id = id_param
    render_json HouseRepository.find(id) || raise(ResourceNotFound.for("House", id))
  end
end
