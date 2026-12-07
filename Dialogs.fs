module Dialogs

open System
open System.Drawing
open System.Text.RegularExpressions
open System.Windows.Forms
open Types
open Dictionary

// All three public functions return Some newDict, or None if the user cancelled
// (or if there was nothing valid to work on).
// Validation lives here. No saving and no refreshing here.

// ---------------------------------------------------------------------------
// Validation (pure functions, no UI)
// ---------------------------------------------------------------------------

let private isEnglishLetter (c: char) : bool =
    (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z')

let private isDigit (c: char) : bool = c >= '0' && c <= '9'

/// Punctuation allowed inside a definition (plus the space).
let private allowedPunctuation = " .,;:'\"()!?-"

let private isAllowedInDefinition (c: char) : bool =
    isEnglishLetter c || isDigit c || allowedPunctuation.IndexOf(c) >= 0

/// Trim and collapse any run of spaces / tabs / new lines into one space.
let private cleanSpaces (text: string) : string =
    if isNull text then "" else Regex.Replace(text.Trim(), @"\s+", " ")

/// English letters only. Parts are separated by ONE space, hyphen or apostrophe,
/// e.g. "spring boot", "well-known", "don't".
let private wordPattern = Regex(@"^[A-Za-z]+(?:[ '-][A-Za-z]+)*$")

let private validateWord (dict: Dict) (raw: string) : Result<string, string> =
    match cleanSpaces raw with
    | "" -> Error "Word cannot be empty."
    | w when not (wordPattern.IsMatch w) ->
        Error
            "The word must use English letters only (A-Z).\nDigits and symbols are not allowed. A single space, hyphen or apostrophe is allowed between letters."
    | w when exists w dict ->
        Error(sprintf "'%s' already exists in the dictionary. Use Edit to change its definition." w)
    | w -> Ok w

let private validateDefinition (raw: string) : Result<string, string> =
    let def = cleanSpaces raw

    let notAllowed =
        def
        |> Seq.filter (isAllowedInDefinition >> not)
        |> Seq.distinct
        |> Seq.truncate 5
        |> Seq.map string
        |> String.concat " "

    let wordCount = def.Split([| ' ' |], StringSplitOptions.RemoveEmptyEntries).Length

    match def with
    | "" -> Error "Definition cannot be empty."
    | _ when notAllowed <> "" ->
        Error(sprintf "The definition must use English characters only.\nNot allowed: %s" notAllowed)
    | _ when wordCount < 2 -> Error "The definition must be a sentence of at least two words."
    | _ when not (def.[0] >= 'A' && def.[0] <= 'Z') -> Error "The definition must start with a capital letter."
    | _ when ".!?".IndexOf(def.[def.Length - 1]) < 0 ->
        Error "The definition must end with a full stop (.), a question mark (?) or an exclamation mark (!)."
    | _ when Regex.IsMatch(def, @"\s[,.;:!?]") -> Error "Do not put a space before punctuation marks."
    | _ when Regex.IsMatch(def, @"[,;:][A-Za-z0-9]") ->
        Error "Put a space after a comma, semicolon or colon."
    | _ -> Ok def

// ---------------------------------------------------------------------------
// The window shared by Add and Edit
// ---------------------------------------------------------------------------

let private hintText =
    "English only. The definition is a sentence: start with a capital letter and end with . ! or ?"

/// Shows the form. Returns Some (word, definition) when the user pressed OK
/// with valid input, None when the user cancelled.
let private showForm
    (title: string)
    (isNew: bool)
    (dict: Dict)
    (initialWord: string)
    (initialDef: string)
    : (string * string) option =

    use form =
        new Form(
            Text = title,
            ClientSize = Size(420, 340),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MinimizeBox = false,
            MaximizeBox = false,
            ShowInTaskbar = false
        )

    let lblWord = new Label(Text = "Word:", Left = 15, Top = 10, AutoSize = true)
    let txtWord = new TextBox(Left = 15, Top = 30, Width = 390, Text = initialWord, ReadOnly = not isNew)
    let lblDef = new Label(Text = "Definition:", Left = 15, Top = 65, AutoSize = true)

    let txtDef =
        new TextBox(
            Left = 15,
            Top = 85,
            Width = 390,
            Height = 150,
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Text = initialDef
        )

    let lblHint =
        new Label(Text = hintText, Left = 15, Top = 245, Width = 390, Height = 45, ForeColor = Color.DimGray)

    let btnOk = new Button(Text = "OK", Left = 235, Top = 300, Width = 80)

    let btnCancel =
        new Button(Text = "Cancel", Left = 325, Top = 300, Width = 80, DialogResult = DialogResult.Cancel)

    let controls : Control list = [ lblWord; txtWord; lblDef; txtDef; lblHint; btnOk; btnCancel ]
    controls |> List.iter (fun c -> form.Controls.Add c)

    form.AcceptButton <- btnOk
    form.CancelButton <- btnCancel
    form.Shown.Add(fun _ -> (if isNew then txtWord else txtDef).Focus() |> ignore)

    // a ref cell, because closures cannot capture `let mutable`
    let result : (string * string) option ref = ref None

    btnOk.Click.Add(fun _ ->
        let outcome =
            match isNew with
            | true ->
                validateWord dict txtWord.Text
                |> Result.bind (fun w -> validateDefinition txtDef.Text |> Result.map (fun d -> w, d))
            | false ->
                // editing: the word is locked, only the definition can change
                validateDefinition txtDef.Text |> Result.map (fun d -> initialWord, d)

        match outcome with
        | Ok pair ->
            result.Value <- Some pair
            form.DialogResult <- DialogResult.OK // this closes the window
        | Error msg ->
            // the window stays open so the user can fix the input
            MessageBox.Show(msg, "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            |> ignore)

    form.ShowDialog() |> ignore
    result.Value

let private showInfo (message: string) : unit =
    MessageBox.Show(message, "Dictionary", MessageBoxButtons.OK, MessageBoxIcon.Information)
    |> ignore

// ---------------------------------------------------------------------------
// Public API
// ---------------------------------------------------------------------------

let showAdd (dict: Dict) : Dict option =
    showForm "Add word" true dict "" ""
    |> Option.map (fun (word, definition) -> add word definition dict)

let showEdit (word: string) (dict: Dict) : Dict option =
    let key = cleanSpaces word

    match Map.tryFind (normalize key) dict with
    | None ->
        showInfo "Select a word from the list first."
        None
    | Some currentDefinition ->
        showForm "Edit word" false dict (normalize key) currentDefinition
        |> Option.map (fun (w, definition) -> update w definition dict)

let confirmDelete (word: string) (dict: Dict) : Dict option =
    let key = cleanSpaces word

    match exists key dict with
    | false ->
        showInfo "Select a word from the list first."
        None
    | true ->
        let answer =
            MessageBox.Show(
                sprintf "Delete '%s'?" key,
                "Confirm delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

        match answer with
        | DialogResult.Yes -> Some(delete key dict)
        | _ -> None