open System.IO

let input = File.ReadAllLines @"2026\Day2\day2input.txt"

let startString = "oygbvr"
let example1 = "roygbv"
let example2 = "vbgyor"
let example3 = "vvvvvv"

type ProgramState = {
    currentMap: string array
    currentProgram: char array
    currentInstruction: char
    distance: int
}

let initialState1 = {
    currentMap = [| startString |]
    currentProgram = example1.ToCharArray() |> Array.tail
    currentInstruction = example1.ToCharArray() |> Array.head
    distance = 0
}

let findMove state = 
    let startChunk, endChunk =
        state.currentMap.[0].Split state.currentInstruction
        |> fun arr -> arr.[0], arr.[1]
    
    [| endChunk; startChunk; state.currentInstruction.ToString() |]

findMove initialState1
