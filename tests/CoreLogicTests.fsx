// run from the repo root: dotnet fsi tests/CoreLogicTests.fsx
#load "../Types.fs" "../Dictionary.fs"

open Dictionary

let check name result =
    printfn "%s  %s" (if result then "PASS" else "FAIL") name

let d1 = add "Apple" "A fruit." empty
let d2 = add "book" "A set of pages." d1

check "normalize" (normalize "  Apple " = "apple")
check "normalize null" (normalize null = "")
check "add then exists, any case" (exists "apple" d1 && exists "APPLE" d1)
check "add ignores an empty word" (add "  " "Nothing." empty = empty)
check "add returns a new map, old one unchanged" (exists "book" d2 && not (exists "book" d1))
check "update an existing word" (Map.find "apple" (update "APPLE" "A red fruit." d1) = "A red fruit.")
check "update a missing word changes nothing" (update "pear" "A fruit." d1 = d1)
check "delete an existing word" (not (exists "apple" (delete "Apple" d1)))
check "delete a missing word is safe" (delete "pear" d1 = d1)
