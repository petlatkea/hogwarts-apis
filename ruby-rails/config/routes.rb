Rails.application.routes.draw do
  scope path: "/api" do
    resources :houses, only: %i[index show]

    resources :teachers, except: %i[new edit]
    resources :students, except: %i[new edit]

    resources :courses, except: %i[new edit] do
      member do
        put "students/:student_id", action: :add_student
        delete "students/:student_id", action: :remove_student
      end
    end
  end

  # Anything else: render a problem+json 404 instead of Rails' default routing error page.
  match "*unmatched", to: "errors#not_found", via: :all
end
