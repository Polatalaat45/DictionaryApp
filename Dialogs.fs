module Dialogs

open Types

// all return Some newDict, or None if cancelled
// validation: empty word, empty definition, duplicate word
// no saving and no refreshing here

let showAdd (dict: Dict) : Dict option =
    failwith "todo"

let showEdit (word: string) (dict: Dict) : Dict option =
    failwith "todo"

let confirmDelete (word: string) (dict: Dict) : Dict option =
    failwith "todo"
