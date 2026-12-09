module Dictionary

open Types

let empty : Dict = Map.empty

// trim + lowercase
let normalize (word: string) : string =
    if isNull word then "" else word.Trim().ToLower()

let exists (word: string) (dict: Dict) : bool =
    Map.containsKey (normalize word) dict

// ignore an empty word
let add (word: string) (definition: string) (dict: Dict) : Dict =
    let key = normalize word
    if key = "" then dict
    else Map.add key definition dict

// only if the word exists
let update (word: string) (definition: string) (dict: Dict) : Dict =
    if exists word dict then Map.add (normalize word) definition dict
    else dict

let delete (word: string) (dict: Dict) : Dict =
    Map.remove (normalize word) dict
