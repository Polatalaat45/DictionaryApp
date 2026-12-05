module Storage

open System
open System.IO
open System.Text
open System.Text.Json
open System.Text.Encodings.Web
open System.Collections.Generic
open Types


let private jsonOptions =
    JsonSerializerOptions(
        WriteIndented = true,
     
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    )



let save (path: string) (dict: Dict) : Result<unit, string> =
    try
        if String.IsNullOrWhiteSpace(path) then
            Error "Invalid file path."
        else
            let fullPath = Path.GetFullPath(path)

            let directory = Path.GetDirectoryName(fullPath)

            if not (String.IsNullOrWhiteSpace(directory)) then
                Directory.CreateDirectory(directory) |> ignore

           
            let data = Dictionary<string, string>()

            dict
            |> Map.iter (fun word definition ->
                data.Add(word, definition)
            )

           
            let json =
                JsonSerializer.Serialize(data, jsonOptions)

           
            File.WriteAllText(fullPath, json, UTF8Encoding(false))

            Ok ()

    with
    | ex -> Error ex.Message



let loadWithError (path: string) : Result<Dict, string> =
    try
        if String.IsNullOrWhiteSpace(path) then
            Error "Invalid file path."
        else
            let fullPath = Path.GetFullPath(path)

            if not (File.Exists(fullPath)) then
                Error "File does not exist."
            else
                let json = File.ReadAllText(fullPath)

                if String.IsNullOrWhiteSpace(json) then
                    Error "The JSON file is empty."
                else
                    let data =
                        JsonSerializer.Deserialize<Dictionary<string, string>>(
                            json,
                            jsonOptions
                        )

                    if isNull data then
                        Error "Invalid JSON data."
                    else
                        
                        let result =
                            data
                            |> Seq.fold (fun acc pair ->
                                let definition =
                                    if isNull pair.Value then
                                        ""
                                    else
                                        pair.Value

                                Map.add pair.Key definition acc
                            ) Map.empty

                        Ok result

    with
    | ex -> Error ex.Message

let load (path: string) : Dict =
    match loadWithError path with
    | Ok dict -> dict
    | Error _ -> Map.empty
