entity-effect-guidebook-modify-fluid-production =
    { $chance ->
        [1] { $deltasign ->
                [1] Increases
                [0] Doesn't change
                *[-1] Decreases
            }
        *[other] { $deltasign ->
                    [1] increase
                    [0] not change
                    *[-1] decrease
                 }
    } bodily fluid production to {NATURALPERCENT($modifier, 2)} that of the normal amount.
