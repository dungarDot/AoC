open System.IO

let input = File.ReadAllLines @"2026\Day2\day2input.txt"

let startString = "oygbv"
let example1 = "roygbv"
let example2 = "vbgyor"
let example3 = "vvvvvv"

type ProgramState = {
    currentMap: string
    currentProgram: char array
    currentInstruction: char
    distance: int
}

let initialState1 = {
    currentMap = startString
    currentProgram = example1.ToCharArray() |> Array.tail
    currentInstruction = example1.ToCharArray() |> Array.head
    distance = 0
}
let findMove state = 
    state.currentMap.Split state.currentInstruction

