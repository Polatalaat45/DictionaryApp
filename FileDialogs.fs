
module FileDialogs

open System.Windows.Forms

let pickSavePath () : string option =

    use dialog = new SaveFileDialog()

    dialog.Filter <- "JSON files (*.json)|*.json"
    dialog.Title <- "Save Dictionary"
    dialog.DefaultExt <- "json"
    dialog.AddExtension <- true
    dialog.FileName <- "dictionary.json"

    match dialog.ShowDialog() with
    | DialogResult.OK -> Some dialog.FileName
    | _ -> None



let pickOpenPath () : string option =

    use dialog = new OpenFileDialog()

    dialog.Filter <- "JSON files (*.json)|*.json"
    dialog.Title <- "Open Dictionary"
    dialog.CheckFileExists <- true
    dialog.Multiselect <- false

    match dialog.ShowDialog() with
    | DialogResult.OK -> Some dialog.FileName
    | _ -> None
