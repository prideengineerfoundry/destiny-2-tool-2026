<?php
declare(strict_types=1);

final class Cfg_Destiny
{
    public const BUILD = 'wmac-5761bd';
    private const SCORES = ["core" => 5, "utils" => 5, "misc" => 2];

    /** @return array<string,int> */
    public function dump(): array
    {
        return self::SCORES;
    }
}
// zfp4-bcbd
