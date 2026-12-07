// For more information see https://aka.ms/fsharp-console-apps

module Program

open System

[<EntryPoint>]
[<STAThread>]
let main argv =

    printfn "===== Digital Dictionary ====="
    printfn "1. Save Dictionary"
    printfn "2. Open Dictionary"
    printfn "3. Exit"

    printf "Choose an option: "

    match Console.ReadLine() with

    | "1" ->
        match FileDialogs.pickSavePath() with
        | Some path ->
            printfn "Selected save path: %s" path
        | None ->
            printfn "Save operation cancelled."

    | "2" ->
        match FileDialogs.pickOpenPath() with
        | Some path ->
            printfn "Selected open path: %s" path
        | None ->
            printfn "Open operation cancelled."

    | _ ->
        printfn "Goodbye!"

    0
