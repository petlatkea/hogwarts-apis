# Thin wrapper around ActiveRecord's connection for hand-written SQL.
#
# Named binds (:name) are quoted by ActiveRecord's own sanitizer, so values are never
# concatenated into the SQL by hand. Rows come back as hashes with string keys; the
# PostgreSQL adapter already decodes integers, booleans, etc.
#
# Everything runs uncached: ActiveRecord's per-request query cache is keyed by SQL text,
# which would be wrong for statements like INSERT ... RETURNING.
module Db
  class << self
    # @return [Array<Hash>]
    def select_all(sql, binds = {})
      run(sql, binds) { |connection, statement| connection.select_all(statement).to_a }
    end

    # @return [Hash, nil]
    def select_one(sql, binds = {})
      select_all(sql, binds).first
    end

    # First column of the first row, e.g. for INSERT ... RETURNING id.
    def select_value(sql, binds = {})
      run(sql, binds) { |connection, statement| connection.select_value(statement) }
    end

    # INSERT / UPDATE / DELETE.
    # @return [Integer] number of affected rows
    def execute(sql, binds = {})
      run(sql, binds) { |connection, statement| connection.update(statement) }
    end

    private

    def run(sql, binds)
      statement = binds.empty? ? sql : ActiveRecord::Base.sanitize_sql_array([ sql, binds ])

      ActiveRecord::Base.uncached do
        ActiveRecord::Base.with_connection { |connection| yield connection, statement }
      end
    end
  end
end
