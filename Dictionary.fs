module Dictionary

open Types

let empty : Dict = Map.empty

// trim + lowercase
let normalize (word: string) : string =
    if isNull word then "" else word.Trim().ToLower()

let exists (word: string) (dict: Dict) : bool =
    Map.containsKey (normalize word) dict

let add (word: string) (definition: string) (dict: Dict) : Dict =
    failwith "todo"

let update (word: string) (definition: string) (dict: Dict) : Dict =
    failwith "todo"

let delete (word: string) (dict: Dict) : Dict =
    failwith "todo"
