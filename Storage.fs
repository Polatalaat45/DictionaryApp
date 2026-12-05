module Storage

open Types

// must not crash on io errors
let save (path: string) (dict: Dict) : unit =
    failwith "todo"

// missing or broken file returns an empty dict
let load (path: string) : Dict =
    failwith "todo"
