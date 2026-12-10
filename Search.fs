module Search

open System
open Types

// case-insensitive, full or partial match, empty query returns everything
let search (query: string) (dict: Dict) : (string * string) list =
    let q = if isNull query then "" else query.Trim()

    dict
    |> Map.filter (fun word _ ->
        word.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0)
    |> Map.toList
