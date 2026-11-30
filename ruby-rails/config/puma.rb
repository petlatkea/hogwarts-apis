max_threads_count = ENV.fetch("RAILS_MAX_THREADS", 3)
min_threads_count = ENV.fetch("RAILS_MIN_THREADS") { max_threads_count }
threads min_threads_count, max_threads_count

port ENV.fetch("PORT", 8080)

plugin :tmp_restart

pidfile ENV["PIDFILE"] if ENV["PIDFILE"]
