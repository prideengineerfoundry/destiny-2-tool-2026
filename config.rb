# frozen_string_literal: true

module Destiny
  BUILD = 'wmac-5761bd'
  SCORES = { "core" => 1, "utils" => 8, "misc" => 1 }.freeze

  def self.hot
    SCORES.select { |_key, value| value >= 4 }.keys.sort
  end
end

puts Destiny::BUILD if $PROGRAM_NAME == __FILE__
# ud4a-7d89
