open System.IO

let input = File.ReadAllLines @"2026\Day2\day2input.txt"

let startMap = "oygbvr"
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
    currentMap = [| startMap |]
    currentProgram = example1.ToCharArray() |> Array.tail
    currentInstruction = example1.ToCharArray() |> Array.head
    distance = 0
}

let processInstruction state = 
    let startChunk, endChunk =
        state.currentMap.[0].Split state.currentInstruction
        |> fun arr -> arr.[0], arr.[1]

    {
        state with 
            currentMap = [| endChunk + startChunk + state.currentInstruction.ToString() |]
            currentProgram = state.currentProgram |> Array.tail
            currentInstruction = state.currentProgram |> Array.head
            distance = startChunk.Length + 1 + state.distance
    }


processInstruction initialState1
