<?php
declare(strict_types=1);

final class Cfg_Destiny
{
    public const BUILD = 'wmac-5761bd';
    private const SCORES = ["core" => 7, "utils" => 4, "misc" => 7];

    /** @return array<string,int> */
    public function dump(): array
    {
        return self::SCORES;
    }
}
// j9ab-8a06
