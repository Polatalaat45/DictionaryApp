open Types
open System.IO

[<EntryPoint>]
let main argv =

    let dict: Dict =
        Map.ofList [
            ("apple", "A fruit")
            ("book", "A collection of pages")
            ("computer", "An electronic device")
        ]

    printfn "===== STORAGE TEST ====="

    // Test 1: Save
    printfn "\n1. Testing Save..."

    match Storage.save "dictionary.json" dict with
    | Ok () ->
        printfn "Save successful!"

    | Error message ->
        printfn "Save failed: %s" message

    // Test 2: Load
    printfn "\n2. Testing Load..."

    let loadedDict = Storage.load "dictionary.json"

    printfn "Loaded Dictionary:"
    printfn "%A" loadedDict

    // Test 3: Missing file
    printfn "\n3. Testing Missing File..."

    match Storage.loadWithError "missing.json" with
    | Ok data ->
        printfn "%A" data

    | Error message ->
        printfn "Error handled: %s" message

    // Test 4: Empty file
    printfn "\n4. Testing Empty File..."

    File.WriteAllText("empty.json", "")

    match Storage.loadWithError "empty.json" with
    | Ok data ->
        printfn "%A" data

    | Error message ->
        printfn "Error handled: %s" message

    printfn "\n===== TEST FINISHED ====="

    0
