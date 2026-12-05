module SearchPanel

open System.Windows.Forms
open Types

// getDict gives the current dict, onResults receives the search result
// the TextBox inside must be named "searchBox"
// never touches the word list
let create (getDict: unit -> Dict) (onResults: (string * string) list -> unit) : Panel =
    failwith "todo"
