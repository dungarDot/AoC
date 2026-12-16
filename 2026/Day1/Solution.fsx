open System.IO

let input = File.ReadAllLines @"2026\Day1\day1input.txt"

let part1 input =
    input
    |> Array.countBy id
    |> Array.Parallel.sortByDescending snd
    |> Array.take 3
    |> Array.Parallel.map (fst >> int)
    |> Array.Parallel.reduce (*)

part1 input