let example = 
    [| 
        57
        57
        55
        57
        76
        78
        57
        45
        43
        78
        43
        76
        43
        78
        57
        45
        57
        76
        43
        43
        76
    |]

example
|> Array.countBy id
|> Array.Parallel.sortByDescending snd
|> Array.take 3
|> Array.Parallel.map fst
|> Array.Parallel.reduce (*)