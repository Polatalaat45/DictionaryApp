module MainForm

open System.Windows.Forms
open Types

let create () : Form =
    let form = new Form(Text = "Dictionary", Width = 800, Height = 600)

    // the only dict in the app
    let dict : Dict ref = ref Map.empty

    let wordList = new ListBox(Dock = DockStyle.Left, Width = 250)
    let definitionBox = new TextBox(Multiline = true, ReadOnly = true, Dock = DockStyle.Fill)

    // rebuilds wordList from the text in searchBox
    let refresh () : unit =
        failwith "todo"

    // todo: SearchPanel.create and add it to the form
    // todo: buttons Add, Edit, Delete, Save, Load
    // todo: match on Option results from Dialogs and FileDialogs, then call Storage and refresh

    form
