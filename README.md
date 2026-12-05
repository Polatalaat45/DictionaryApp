# Dictionary App (F#)

PL-3 team project. Windows Forms dictionary with search and JSON save/load.

## Run

    dotnet run

## Files and owners

| File | Owner |
|---|---|
| Types.fs, Dictionary.fs | Core Logic |
| Search.fs | Search |
| Storage.fs | Storage |
| MainForm.fs | Main UI |
| SearchPanel.fs | Search UI |
| Dialogs.fs | Dialogs & Validation |
| FileDialogs.fs, Program.fs | File Dialogs |

Compile order matters in F#, it is set in `DictionaryApp.fsproj`.
