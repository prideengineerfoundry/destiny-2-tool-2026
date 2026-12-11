# frozen_string_literal: true

module Destiny
  BUILD = 'wmac-5761bd'
  SCORES = { "core" => 2, "utils" => 7, "misc" => 8 }.freeze

  def self.hot
    SCORES.select { |_key, value| value >= 3 }.keys.sort
  end
end

puts Destiny::BUILD if $PROGRAM_NAME == __FILE__
# 28n9-f8b3
