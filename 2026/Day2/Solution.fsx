open System.IO

let input = File.ReadAllLines @"2026\Day2\day2input.txt"

let startMap = "oygbvr"

let example0 = "obbvb"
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
    currentProgram = input.[0].ToCharArray() |> Array.tail
    currentInstruction = input.[0].ToCharArray() |> Array.head
    distance = 0
}

let inputState = {
    currentMap = [| startMap |]
    currentProgram = input.[0].ToCharArray() |> Array.tail
    currentInstruction = input.[0].ToCharArray() |> Array.head
    distance = 0
}


let processInstruction state = 
    let startChunk, endChunk =
        state.currentMap.[0].Split state.currentInstruction
        |> fun arr -> arr.[0], arr.[1]
    printfn "current distance %A" (startChunk.Length + 1 + state.distance)

    {   state with 
            currentMap = [| endChunk + startChunk + state.currentInstruction.ToString() |]
            currentProgram = try state.currentProgram |> Array.tail with | _ -> Array.empty
            currentInstruction = try state.currentProgram |> Array.head with | _ -> 'x'
            distance = startChunk.Length + 1 + state.distance
    }

let rec findSolution state =
    match state.currentProgram with
    | [||] -> 
        let finalState = processInstruction state
        finalState.distance
    | _ -> processInstruction state |> findSolution

let part1Solution = findSolution inputState
