module MainForm

open System.Drawing
open System.Windows.Forms
open Types

let create () : Form =
    let form =
        new Form(
            Text = "Digital Dictionary",
            Width = 800,
            Height = 600,
            MinimumSize = Size(600, 400),
            StartPosition = FormStartPosition.CenterScreen,
            Font = new Font("Segoe UI", 11.0f)
        )

    // the only dict in the app + "has unsaved changes" flag
    let dict : Dict ref = ref Map.empty
    let dirty = ref false

    let wordList = new ListBox(Dock = DockStyle.Fill, IntegralHeight = false)

    let definitionBox =
        new TextBox(Multiline = true, ReadOnly = true, Dock = DockStyle.Fill,
                    ScrollBars = ScrollBars.Vertical, BackColor = SystemColors.Window)

    let statusLabel = new Label(Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft)

    let msg (icon: MessageBoxIcon) (text: string) : unit =
        MessageBox.Show(text, "Dictionary", MessageBoxButtons.OK, icon) |> ignore

    let confirmDiscard () : bool =
        not dirty.Value
        || MessageBox.Show("You have unsaved changes. Continue and discard them?", "Unsaved changes",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes

    // list helper

    let selectedWord () : string =
        match wordList.SelectedItem with
        | :? string as w -> w
        | _ -> ""

    let showDefinition () : unit =
        definitionBox.Text <- dict.Value |> Map.tryFind (selectedWord ()) |> Option.defaultValue ""

    let selectWord (word: string) : unit =
        let i = wordList.Items.IndexOf word
        if i >= 0 then wordList.SelectedIndex <- i

    // SearchPanel callback
    let fillList (results: (string * string) list) : unit =
        let previous = selectedWord ()
        wordList.BeginUpdate()
        wordList.Items.Clear()
        results |> List.iter (fun (word, _) -> wordList.Items.Add word |> ignore)
        wordList.EndUpdate()
        statusLabel.Text <- sprintf "Showing %d of %d words" results.Length dict.Value.Count
        selectWord previous
        showDefinition ()

    wordList.SelectedIndexChanged.Add(fun _ -> showDefinition ())

    //search panel + refresh 

    let searchPanel = SearchPanel.create (fun () -> dict.Value) fillList
    let searchBox = searchPanel.Controls.["searchBox"] :?> TextBox

    // rebuilds wordList from the text in searchBox
    let refresh () : unit = fillList (Search.search searchBox.Text dict.Value)

    // every change to the dictionary goes through here
    let applyChange (newDict: Dict) : unit =
        dict.Value <- newDict
        dirty.Value <- true
        refresh ()

    //button actions 

    let onAdd () : unit =
        let before = dict.Value

        match Dialogs.showAdd before with
            | Some updated ->
                applyChange updated
                updated
                |> Map.tryFindKey (fun key _ -> not (Map.containsKey key before))
                |> Option.iter selectWord
            | None -> ()

    let onEdit () : unit =
        match Dialogs.showEdit (selectedWord ()) dict.Value with
        | Some updated -> applyChange updated
        | None -> ()

    let onDelete () : unit =
        match Dialogs.confirmDelete (selectedWord ()) dict.Value with
        | Some updated -> applyChange updated
        | None -> ()

    let onSave () : unit =
        match FileDialogs.pickSavePath () with
        | None -> ()
        | Some path ->
            match Storage.save path dict.Value with
            | Ok () ->
                dirty.Value <- false
                msg MessageBoxIcon.Information (sprintf "Saved %d words to:\n%s" dict.Value.Count path)
            | Error e -> msg MessageBoxIcon.Error ("Could not save the file.\n" + e)

    let onLoad () : unit =
        if confirmDiscard () then
            match FileDialogs.pickOpenPath () with
            | None -> ()
            | Some path ->
                match Storage.loadWithError path with
                | Ok loaded ->
                    // re-add through Dictionary.add so every key is trimmed + lowercase
                    dict.Value <- loaded |> Map.fold (fun acc k v -> Dictionary.add k v acc) Dictionary.empty
                    dirty.Value <- false
                    refresh ()
                | Error e -> msg MessageBoxIcon.Error ("Could not load the file.\n" + e)

    //  buttons + shortcut 

    let buttonBar = new FlowLayoutPanel(Dock = DockStyle.Fill)

    [ "Add", onAdd; "Edit", onEdit; "Delete", onDelete; "Save", onSave; "Load", onLoad ]
    |> List.iter (fun (text, action) ->
        let button = new Button(Text = text, Width = 90, Height = 30)
        button.Click.Add(fun _ -> action ())
        buttonBar.Controls.Add button)

    wordList.DoubleClick.Add(fun _ -> onEdit ())
    wordList.KeyDown.Add(fun e -> if e.KeyCode = Keys.Delete then onDelete ())
 
    let split = new SplitContainer(Dock = DockStyle.Fill)
    split.Panel1.Controls.Add wordList
    split.Panel2.Controls.Add definitionBox
    form.Load.Add(fun _ -> split.SplitterDistance <- 250)

    searchPanel.Dock <- DockStyle.Fill

    let layout = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4)
    layout.ColumnStyles.Add(ColumnStyle(SizeType.Percent, 100.0f)) |> ignore

    [ RowStyle(SizeType.Absolute, 34.0f); RowStyle(SizeType.Percent, 100.0f)
      RowStyle(SizeType.Absolute, 44.0f); RowStyle(SizeType.Absolute, 24.0f) ]
    |> List.iter (layout.RowStyles.Add >> ignore)

    let parts : Control list = [ searchPanel; split; buttonBar; statusLabel ]
    parts |> List.iteri (fun row c -> layout.Controls.Add(c, 0, row))

    form.Controls.Add layout
    form.FormClosing.Add(fun e -> if not (confirmDiscard ()) then e.Cancel <- true)

    form
