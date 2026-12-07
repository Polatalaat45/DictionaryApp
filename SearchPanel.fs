module SearchPanel

open System.Windows.Forms
open Types

/// Creates the search panel (a Panel containing a TextBox named "searchBox").
///
/// getDict   : returns the CURRENT dictionary (MainForm owns the only dict ref,
///             so we ask it each time instead of keeping our own copy)
/// onResults : callback invoked on every text change with the search result
///
/// The panel never touches the word list. It only calls onResults.
let create (getDict: unit -> Dict) (onResults: (string * string) list -> unit) : Panel =
    let panel =
        new Panel(
            Dock = DockStyle.Top,
            Height = 32,
            Padding = Padding(4)
        )

    let searchBox =
        new TextBox(
            Name = "searchBox",
            Dock = DockStyle.Fill,
            PlaceholderText = "Search..."
        )

    // debounce: wait 250ms after the last keystroke before searching
    let timer = new Timer(Interval = 250)

    let runSearch () =
        let results = Search.search searchBox.Text (getDict ())
        onResults results

    timer.Tick.Add(fun _ ->
        timer.Stop()
        runSearch())

    searchBox.TextChanged.Add(fun _ ->
        timer.Stop()
        timer.Start())

    panel.Controls.Add searchBox

    // show all words on startup (empty query returns everything)
    runSearch()

    panel
