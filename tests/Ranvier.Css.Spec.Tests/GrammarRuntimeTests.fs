module Ranvier.Css.Spec.GrammarRuntimeTests

open System
open Expecto
open Ranvier.Css.Internal.GrammarRuntime

let private node id kind children =
    {
        Id = id
        Kind = kind
        Text = ""
        Target = -1
        Children = children
        Separators = [||]
        Minimum = 0
        Maximum = -1
        CommaSeparated = false
        Lower = None
        Upper = None
    }

let private fixture () =
    [|
        { node 0 0 [||] with Text = "length" }
        { node 1 0 [||] with Text = "angle" }
        { node 2 1 [||] with Text = "auto" }
        { node 3 2 [||] with
            Target = 0
            Lower = Some (0., "px")
            Upper = Some (100., "px")
        }
        node 4 3 [| 2; 3 |]
        { node 5 7 [| 2 |] with
            Minimum = 0
            Maximum = 1
        }
        { node 6 4 [| 5; 3 |] with
            Separators = [| ""; " " |]
        }
        node 7 4 [| 2; 3 |]
        node 8 6 [| 2; 3 |]
        { node 9 7 [| 0 |] with
            Minimum = 1
            Maximum = 2
            CommaSeparated = true
        }
        { node 10 9 [| 3 |] with
            Text = "fit-content"
        }
        { node 11 10 [| 3 |] with Text = "[" }
        node 12 8 [| 5 |]
        { node 13 2 [||] with Target = 14 }
        { node 14 2 [||] with Target = 13 }
        node 15 11 [| 2 |]
        node 16 12 [| 2 |]
        { node 17 2 [||] with
            Target = 0
            Lower = Some (0., "px")
            Upper = Some (5., "px")
        }
        { node 18 2 [||] with
            Target = 0
            Lower = Some (6., "px")
            Upper = Some (100., "px")
        }
        node 19 3 [| 17; 18 |]
        { node 20 9 [||] with Text = "paint" }
        node 21 5 [| 5; 3 |]
        { node 22 1 [||] with Text = "" }
        node 23 6 [| 22 |]
        { node 24 2 [||] with Target = 25 }
        node 25 3 [| 24; 5 |]
        node 26 4 [| 24; 3 |]
        { node 27 0 [||] with
            Text = "number-token"
        }
        { node 28 2 [||] with
            Target = 27
            Text = "number-token"
        }
        { node 29 2 [||] with
            Target = 27
            Text = "number-token"
        }
        { node 30 0 [||] with
            Text = "percentage"
        }
        node 31 3 [| 0; 30 |]
        node 32 3 [| 0; 30 |]
        { node 33 2 [||] with
            Target = 30
            Lower = Some (0., "%")
            Upper = Some (100., "%")
        }
        node 34 3 [| 3; 33 |]
    |]

/// <summary>Color-function shapes: optional keyword groups, fixed channels, slash groups, comma lists and legacy commas.</summary>
let private colorFixture () =
    [|
        { node 0 0 [||] with Text = "number" }
        { node 1 0 [||] with
            Text = "percentage"
        }
        { node 2 1 [||] with Text = "none" }
        node 3 3 [| 0; 1; 2 |]
        { node 4 0 [||] with Text = "color" }
        { node 5 1 [||] with Text = "from" }
        { node 6 4 [| 5; 4 |] with
            Separators = [| ""; " " |]
        }
        { node 7 7 [| 6 |] with
            Minimum = 0
            Maximum = 1
        }
        { node 8 1 [||] with Text = "/" }
        { node 9 4 [| 8; 3 |] with
            Separators = [| ""; " " |]
        }
        { node 10 7 [| 9 |] with
            Minimum = 0
            Maximum = 1
        }
        { node 11 7 [| 3 |] with
            Minimum = 3
            Maximum = 3
        }
        { node 12 4 [| 7; 11; 10 |] with
            Separators = [| ""; " "; " " |]
        }
        { node 13 9 [| 12 |] with Text = "rgb" }
        { node 14 7 [| 15 |] with
            Minimum = 0
            Maximum = 1
        }
        { node 15 0 [||] with Text = "method" }
        { node 16 1 [||] with Text = "," }
        { node 17 7 [| 18 |] with
            Minimum = 0
            Maximum = 1
        }
        { node 18 2 [||] with
            Target = 1
            Text = "percentage"
            Lower = Some (0., "%")
            Upper = Some (100., "%")
        }
        node 19 5 [| 4; 17 |]
        { node 20 7 [| 19 |] with
            Minimum = 1
            Maximum = -1
            CommaSeparated = true
        }
        { node 21 4 [| 14; 16; 20 |] with
            Separators = [| ""; ""; " " |]
        }
        { node 22 9 [| 21 |] with Text = "mix" }
        { node 23 4 [| 0; 16; 0; 16; 24 |] with
            Separators = [| ""; ""; " "; ""; " " |]
        }
        { node 24 7 [| 0 |] with
            Minimum = 0
            Maximum = 1
        }
        node 25 6 [| 0; 1 |]
        { node 26 9 [| 25 |] with
            Text = "unordered"
        }
        { node 27 7 [| 24 |] with
            Minimum = 0
            Maximum = 1
        }
        { node 28 9 [| 27 |] with
            Text = "nested"
        }
        { node 29 4 [| 0; 16; 24; 16; 0 |] with
            Separators = [| ""; ""; " "; ""; " " |]
        }
        node 30 4 [| 16; 0 |]
        { node 31 9 [| 30 |] with
            Text = "leading"
        }
        { node 32 4 [| 0; 16; 0 |] with
            Separators = [| ""; " "; "" |]
        }
    |]

/// <summary>Bounds on a terminal, on an alias two references above it, on one side of a number and on a boolean template.</summary>
let private boundedFixture () =
    [|
        { node 0 0 [||] with
            Text = "length"
            Lower = Some (0., "px")
            Upper = Some (10., "px")
        }
        { node 1 2 [||] with Target = 0 }
        { node 2 2 [||] with
            Target = 1
            Lower = Some (2., "px")
            Upper = Some (8., "px")
        }
        { node 3 0 [||] with Text = "number" }
        { node 4 2 [||] with
            Target = 3
            Lower = Some (1., "")
        }
        { node 5 2 [||] with
            Target = 3
            Upper = Some (1., "")
        }
        { node 6 11 [| 0 |] with
            Lower = Some (3., "px")
        }
    |]

/// <summary>Identities far apart and listed out of order.</summary>
let private sparseFixture () =
    [|
        { node 7 0 [||] with Text = "length" }
        { node 123456 2 [||] with
            Target = 7
            Lower = Some (0., "px")
        }
        node 1000 3 [| 123456; 40 |]
        { node 40 1 [||] with Text = "auto" }
    |]

let private rejects action =
    Expect.throwsT<ArgumentException> action "Invalid construction must retain its runtime guard."

/// <summary>Returns the parameter name and message of the argument error raised by an action.</summary>
let private failure (action: unit -> ValueData) =
    let raised =
        try
            action () |> ignore
            None
        with :? ArgumentException as error ->
            Some (error.ParamName, error.Message)

    match raised with
    | Some found -> found
    | None -> failtest "Expected an argument error."

let private rangeExceeded =
    "input", "CSS numeric range exceeded. (Parameter 'input')"

let private unknownNode (id: int) =
    "nodeId",
    "Unknown CSS grammar node: "
    + string id
    + " (Parameter 'nodeId')"

let private field (text: string) =
    string text.Length + ":" + text

let private encode (nodes: Node array) =
    let bound =
        function
        | None -> "", ""
        | Some (magnitude: float, unitName) -> magnitude.ToString ("R", Globalization.CultureInfo.InvariantCulture), unitName

    let fields =
        nodes
        |> Array.collect (fun value ->
            let lower, lowerUnit = bound value.Lower
            let upper, upperUnit = bound value.Upper

            [|
                string value.Id
                string value.Kind
                value.Text
                string value.Target
                value.Children
                |> Array.map string
                |> String.concat ","
                value.Separators
                |> Array.map field
                |> String.concat ""
                string value.Minimum
                string value.Maximum
                (if value.CommaSeparated then "1" else "0")
                lower
                lowerUnit
                upper
                upperUnit
                ""
            |])

    Array.append [| string nodes.Length |] fields
    |> Array.map field
    |> String.concat ""

/// <summary>Checked grammar construction, semantic admission, numeric provenance and portable table decoding.</summary>
let tests =
    testList
        "CSS grammar runtime"
        [
            testCase "flattening rejects structural cycles and expands shared paths independently"
            <| fun () ->
                let table =
                    Table.create
                        [|
                            node 0 4 [| 1 |]
                            node 1 7 [| 0 |]
                            node 2 4 [| 2 |]
                            node 3 4 [| 4; 5 |]
                            node 4 4 [| 6 |]
                            node 5 8 [| 6 |]
                            node 6 0 [||]
                        |]

                for id in [ 0; 1; 2 ] do
                    Expect.isNone (tryParameters table id) "Unsupported cyclic plan"
                    Expect.throwsT<ArgumentException> (fun () -> assemble table id [||] |> ignore) "Assembly rejects the same plan"

                Expect.equal (tryParameters table 3) (Some [| Required (6, ""); Required (6, "") |]) "Both arms of the diamond consume a value"

            testCase "ranged choices try later branches and retain range diagnostics"
            <| fun _ ->
                let table = Table.create (fixture ())

                let px magnitude =
                    number table 0 magnitude "px"

                Expect.equal (admit table 19 (px 42.)).Text "42px" "The second bounded branch remains eligible."
                Expect.equal (admit table 3 (number table 0 1. "in")).Text "1in" "Absolute units use the shared conversion policy."

                for value in [ px -1.; px 101.; number table 0 2. "in"; number table 0 1. "em" ] do
                    rejects (fun () -> admit table 3 value |> ignore)

                let error =
                    try
                        admit table 19 (px 101.) |> ignore
                        failtest "A value outside both ranges must fail."
                    with :? ArgumentException as error ->
                        error

                Expect.stringContains error.Message "range" "Extraction diagnostics must identify the failed range."

            testCase "numeric aliases preserve primitive identity and raw token metadata"
            <| fun _ ->
                let table = Table.create (fixture ())
                let literal = number table 28 1. ""
                Expect.equal literal.NodeId 27 "A reference constructor records its actual numeric terminal."
                Expect.equal (admit table 29 literal).Numeric (Some (1., "")) "Equivalent aliases retain numeric metadata."
                let percentage = number table 31 50. "%"
                Expect.equal percentage.NodeId 30 "A union selects the matching primitive terminal."
                Expect.equal (admit table 34 percentage).Text "50%" "The percentage range is checked against its own unit."

                for magnitude, unitName in [ 101., "%"; 101., "px" ] do
                    rejects (fun () ->
                        admit table 34 (number table 31 magnitude unitName)
                        |> ignore)

                rejects (fun () -> number table 0 Double.NaN "px" |> ignore)

            testCase "computed aliases share equivalent languages without dimension widening"
            <| fun _ ->
                let table = Table.create (fixture ())
                let integer = opaque table 28 "calc(1 + 2)"
                Expect.equal (admit table 29 integer).Text integer.Text "Independent aliases admit the same computed language."
                let mixed = opaque table 31 "calc(100% - 24px)"
                Expect.equal (admit table 32 mixed).NodeId 31 "Admission retains the original computed source identity."
                Expect.equal (admit table 34 mixed).Numeric None "Computed bounds are deferred rather than parsed from text."
                rejects (fun () -> admit table 0 mixed |> ignore)

                rejects (fun () ->
                    admit table 0 (opaque table 1 "calc(2px)")
                    |> ignore)

                rejects (fun () -> admit table 0 (number table 1 2. "deg") |> ignore)

            testCase "admission never manufactures required siblings or function wrappers"
            <| fun _ ->
                let table = Table.create (fixture ())
                let length = number table 0 42. "px"
                Expect.equal (admit table 6 length).Text "42px" "Nullable sequence siblings may be omitted."
                Expect.equal (admit table 21 length).Text "42px" "Nullable all-of siblings may be omitted."
                Expect.equal (admit table 8 length).Text "42px" "An any-of may select one member."
                rejects (fun () -> admit table 7 length |> ignore)
                rejects (fun () -> admit table 10 length |> ignore)

                rejects (fun () ->
                    admit table 10 (opaque table 31 "calc(1px)")
                    |> ignore)

                let wrapped = construct table 10 [| Some length |]
                Expect.equal wrapped.Text "fit-content(42px)" "Only explicit construction wraps a function."
                Expect.equal (admit table 10 wrapped) wrapped "An explicitly constructed function admits itself."
                Expect.equal (construct table 20 [||]).Text "paint()" "Zero-argument functions remain constructible."
                Expect.equal (construct table 11 [| Some length |]).Text "[42px]" "Blocks retain their delimiters."

            testCase "sequences validate arity and every supplied component"
            <| fun _ ->
                let table = Table.create (fixture ())
                let length = number table 0 42. "px"
                Expect.equal (construct table 6 [| Some (token "auto"); Some length |]).Text "auto 42px" "Separators are retained."
                Expect.equal (construct table 6 [| None; Some length |]).Text "42px" "Nullable slots may be omitted."
                rejects (fun () -> construct table 6 [| Some length |] |> ignore)

                rejects (fun () ->
                    construct table 7 [| None; Some length |]
                    |> ignore)

                rejects (fun () ->
                    construct table 6 [| Some (token "bogus"); Some length |]
                    |> ignore)

            testCase "repeat cardinality and separators remain checked"
            <| fun _ ->
                let table = Table.create (fixture ())

                let length magnitude =
                    Some (number table 0 magnitude "px")

                Expect.equal (construct table 9 [| length 1.; length 2. |]).Text "1px, 2px" "Comma repetition retains order."
                Expect.equal (admit table 9 (number table 0 1. "px")).Text "1px" "A permitted singleton is admitted."

                for inputs in [ [||]; [| None |]; [| length 1.; length 2.; length 3. |] ] do
                    rejects (fun () -> construct table 9 inputs |> ignore)

            testCase "required and unordered groups reject empty results"
            <| fun _ ->
                let table = Table.create (fixture ())
                let empty = construct table 5 [||]
                Expect.equal (construct table 12 [| Some (token "auto") |]).Text "auto" "A nonempty required group succeeds."
                rejects (fun () -> construct table 12 [| Some empty |] |> ignore)
                rejects (fun () -> admit table 12 empty |> ignore)
                rejects (fun () -> construct table 8 [| None; None |] |> ignore)
                let blank = construct table 22 [||]
                rejects (fun () -> construct table 23 [| Some blank |] |> ignore)
                rejects (fun () -> admit table 23 blank |> ignore)

            testCase "cycles terminate while nullable exits remain usable"
            <| fun _ ->
                let table = Table.create (fixture ())
                let length = number table 0 42. "px"
                rejects (fun () -> admit table 13 length |> ignore)

                rejects (fun () ->
                    admit table 0 (opaque table 13 "calc(1px)")
                    |> ignore)

                Expect.equal (admit table 26 length).Text "42px" "Cycle detection must retain a productive nullable exit."

            testCase "boolean templates validate operations and opaque templates stay explicit"
            <| fun _ ->
                let table = Table.create (fixture ())
                let keyword = token "auto"
                Expect.equal (boolean table 15 "not" [| keyword |]).Text "not (auto)" "Boolean parentheses remain stable."
                Expect.equal (boolean table 15 "and" [| keyword; keyword |]).Text "(auto) and (auto)" "Boolean members retain order."
                rejects (fun () -> boolean table 15 "and" [||] |> ignore)
                rejects (fun () -> boolean table 15 "xor" [| keyword |] |> ignore)
                rejects (fun () -> construct table 16 [| Some keyword |] |> ignore)

            testCase "table decoding preserves bounds and rejects malformed structure"
            <| fun _ ->
                let table = Table.decode (encode (fixture ()))
                let length = number table 0 42. "px"
                Expect.equal (construct table 10 [| Some length |]).Text "fit-content(42px)" "Decoded children and text retain structure."
                rejects (fun () -> admit table 3 (number table 0 -1. "px") |> ignore)

                for encoded in [ "3:22"; field "1" ] do
                    rejects (fun () -> Table.decode encoded |> ignore)

                rejects (fun () -> Table.create [| node 1 4 [| 22 |] |] |> ignore)

                rejects (fun () ->
                    Table.create [| node 0 0 [||]; node 0 0 [||] |]
                    |> ignore)

            testCase "table creation copies mutable input arrays"
            <| fun _ ->
                let source = fixture ()
                let table = Table.create source
                source[6].Children[ 1 ] <- 1
                source[6].Separators[ 1 ] <- "/"
                source[0] <- node 0 1 [||]
                let length = number table 0 42. "px"

                Expect.equal
                    (construct table 6 [| Some (token "auto"); Some length |]).Text
                    "auto 42px"
                    "Caller mutations cannot change checked grammar."

            testCase "sequence commas beside omitted components follow CSS comma omission"
            <| fun _ ->
                let table = Table.create (colorFixture ())

                let n magnitude =
                    Some (number table 0 magnitude "")

                let comma = Some (token ",")

                Expect.equal
                    (construct table 23 [| n 1.; comma; n 2.; comma; None |]).Text
                    "1, 2"
                    "A trailing comma is omitted when every following component is omitted."

                Expect.equal
                    (construct table 23 [| n 1.; comma; n 2.; comma; Some (construct table 24 [| n 0.5 |]) |]).Text
                    "1, 2, 0.5"
                    "Commas between present components are retained."

                Expect.equal
                    (construct table 29 [| n 1.; comma; None; comma; n 3. |]).Text
                    "1, 3"
                    "Commas made adjacent by an omitted component collapse to one."

                Expect.equal
                    (construct table 31 [| Some (construct table 30 [| comma; n 1. |]) |]).Text
                    "leading(1)"
                    "A comma with every preceding component omitted is removed."

                Expect.equal
                    (construct table 32 [| n 1.; comma; n 2. |]).Text
                    "1, 2"
                    "Commas serialize canonically regardless of specification whitespace."

                let item = construct table 19 [| Some (opaque table 4 "red"); None |]

                Expect.equal
                    (construct table 21 [| None; comma; Some (construct table 20 [| Some item |]) |]).Text
                    "red"
                    "An omitted optional prefix omits its following comma."

            testCase "flattened parameters order required and repeated values before optional groups"
            <| fun _ ->
                let table = Table.create (colorFixture ())

                Expect.equal
                    (tryParameters table 13)
                    (Some
                        [|
                            Required (3, "")
                            Required (3, "")
                            Required (3, "")
                            Optional (4, "from")
                            Optional (3, "")
                        |])
                    "Fixed repetitions expand, keyword groups retain their keyword, and optional groups follow required values."

                Expect.equal
                    (tryParameters table 22)
                    (Some
                        [|
                            Repeated (20, [| Required (4, ""); Optional (18, "") |])
                            Optional (15, "")
                        |])
                    "Comma lists become one repeated parameter whose items keep the same ordering policy."

                Expect.isNone (tryParameters table 26) "Unordered groups require structural constructors."
                Expect.isNone (tryParameters table 28) "Nested optional groups cannot be represented by one optional parameter."

            testCase "assembled functions insert literals, omit optional groups and validate every value"
            <| fun _ ->
                let table = Table.create (colorFixture ())

                let n magnitude =
                    Supplied (number table 0 magnitude "")

                let percent magnitude =
                    Supplied (number table 1 magnitude "%")

                let color name =
                    Supplied (opaque table 4 name)

                Expect.equal
                    (assemble table 13 [| n 255.; n 0.; Supplied (token "none"); Omitted; Omitted |]).Text
                    "rgb(255 0 none)"
                    "Required channels are space separated."

                Expect.equal
                    (assemble table 13 [| n 1.; percent 2.; n 3.; color "red"; percent 50. |]).Text
                    "rgb(from red 1 2% 3 / 50%)"
                    "Optional groups reinsert their keyword and slash literals."

                Expect.equal
                    (assemble
                        table
                        22
                        [|
                            Items [ [| color "red"; percent 40. |]; [| color "blue"; Omitted |] ]
                            Omitted
                        |])
                        .Text
                    "mix(red 40%, blue)"
                    "List items retain item optionality and omit the comma after an omitted prefix."

                Expect.equal
                    (assemble
                        table
                        22
                        [|
                            Items [ [| color "red"; Omitted |] ]
                            Supplied (opaque table 15 "in oklch")
                        |])
                        .Text
                    "mix(in oklch, red)"
                    "A supplied optional prefix retains its comma."

                Expect.equal
                    (admit table 13 (assemble table 13 [| n 1.; n 2.; n 3.; Omitted; Omitted |])).Text
                    "rgb(1 2 3)"
                    "Assembled values carry their function identity for later admission."

                for arguments in
                    [
                        [| n 1.; n 2.; n 3.; Omitted |]
                        [| n 1.; n 2.; n 3.; Omitted; Omitted; Omitted |]
                        [| n 1.; Omitted; n 3.; Omitted; Omitted |]
                        [| n 1.; n 2.; Supplied (token "auto"); Omitted; Omitted |]
                        [| n 1.; n 2.; n 3.; n 4.; Omitted |]
                        [| n 1.; n 2.; Items []; Omitted; Omitted |]
                    ] do
                    rejects (fun () -> assemble table 13 arguments |> ignore)

                for arguments in
                    [
                        [| Items []; Omitted |]
                        [| Items [ [| color "red"; percent 140. |] ]; Omitted |]
                        [| Items [ [| color "red" |] ]; Omitted |]
                        [| color "red"; Omitted |]
                    ] do
                    rejects (fun () -> assemble table 22 arguments |> ignore)

                rejects (fun () -> assemble table 26 [| n 1. |] |> ignore)
                Expect.throwsT<ArgumentNullException> (fun () -> assemble table 13 null |> ignore) "Null arguments are rejected."

            testCase "optional argument helper maps absence to omission"
            <| fun _ ->
                let value = token "none"
                Expect.equal (optional (Some value)) (Supplied value) "A present value is supplied."
                Expect.equal (optional None) Omitted "An absent value is omitted."

            testCase "a terminal's own bounds are inclusive"
            <| fun _ ->
                let table = Table.create (boundedFixture ())

                for magnitude, text in [ 0., "0px"; 10., "10px" ] do
                    let value = number table 0 magnitude "px"

                    Expect.equal
                        (value.NodeId, value.Text, value.Numeric)
                        (0, text, Some (magnitude, "px"))
                        "A magnitude equal to a bound is inside it."

                for magnitude in [ -1.; 11. ] do
                    Expect.equal
                        (failure (fun () -> number table 0 magnitude "px"))
                        rangeExceeded
                        "A magnitude outside the terminal's bounds is rejected."

            testCase "an alias applies its bounds to a value admitted through an unbounded reference"
            <| fun _ ->
                let table = Table.create (boundedFixture ())

                let px magnitude =
                    number table 0 magnitude "px"

                for value in [ px 2.; px 5.; px 8.; number table 0 0.05 "in" ] do
                    Expect.equal (admit table 2 value) value "A value inside the alias's bounds is admitted unchanged."

                for value in [ px 1.; px 9.; number table 0 0.01 "in" ] do
                    Expect.equal (failure (fun () -> admit table 2 value)) rangeExceeded "The alias rejects a value its terminal accepts."

                Expect.equal (admit table 1 (px 1.)) (px 1.) "An unbounded alias adds no check."
                Expect.equal (number table 2 5. "px") (px 5.) "A number created at the alias keeps the terminal's identity."

                Expect.equal (failure (fun () -> number table 2 1. "px")) rangeExceeded "A number created at the alias meets the alias's bounds."

                Expect.equal (construct table 2 [| Some (px 5.) |]) (px 5.) "Construction through the alias admits a value inside its bounds."

                Expect.equal
                    (failure (fun () -> construct table 2 [| Some (px 1.) |]))
                    rangeExceeded
                    "Construction through the alias checks its bounds."

            testCase "a bound in an unrelated unit rejects every magnitude except zero"
            <| fun _ ->
                let table = Table.create (boundedFixture ())

                Expect.equal
                    (failure (fun () -> number table 0 1. "em"))
                    ("input", "Cannot compare CSS units before computed-value resolution. (Parameter 'input')")
                    "A font-relative length has no conversion to the bound's unit."

                let zero = number table 0 0. "em"
                Expect.equal (zero.Text, zero.Numeric) ("0em", Some (0., "em")) "Zero compares as zero in every unit."
                Expect.equal (failure (fun () -> admit table 2 zero)) rangeExceeded "Zero is compared with each bound."

            testCase "a bound on one side leaves the other side open"
            <| fun _ ->
                let table = Table.create (boundedFixture ())

                for nodeId, magnitude, text in [ 4, 1., "1"; 4, 1e300, "1e300"; 5, 1., "1"; 5, -1e300, "-1e300" ] do
                    Expect.equal (number table nodeId magnitude "").Text text "The open side admits any finite magnitude."

                for nodeId, magnitude in [ 4, 0.5; 5, 1.5 ] do
                    Expect.equal
                        (failure (fun () -> number table nodeId magnitude ""))
                        rangeExceeded
                        "The bounded side rejects a magnitude beyond it."

            testCase "a boolean template applies its bounds to its operand's number"
            <| fun _ ->
                let table = Table.create (boundedFixture ())
                let inside = construct table 6 [| Some (number table 0 5. "px") |]
                Expect.equal (inside.NodeId, inside.Text, inside.Numeric) (6, "5px", Some (5., "px")) "The template keeps its operand's number."

                Expect.equal
                    (failure (fun () -> construct table 6 [| Some (number table 0 1. "px") |]))
                    rangeExceeded
                    "The template's lower bound applies to the operand."

            testCase "a number that is not finite is rejected at bounded and unbounded nodes"
            <| fun _ ->
                let table = Table.create (boundedFixture ())

                for nodeId, unitName in [ 0, "px"; 3, "" ] do
                    for magnitude in [ nan; infinity; -infinity ] do
                        Expect.equal
                            (failure (fun () -> number table nodeId magnitude unitName))
                            ("number", "CSS numbers must be finite. (Parameter 'number')")
                            "Only finite numbers become CSS tokens."

            testCase "an identity absent from the table is reported by its number"
            <| fun _ ->
                let table = Table.create (boundedFixture ())

                for id in [ 7; 99; -1; Int32.MaxValue; Int32.MinValue ] do
                    Expect.equal (failure (fun () -> opaque table id "x")) (unknownNode id) "An unknown source identity is rejected."

                Expect.equal (failure (fun () -> number table 7 1. "px")) (unknownNode 7) "An unknown numeric identity is rejected."

                Expect.equal
                    (failure (fun () -> admit table 1000 (number table 0 1. "px")))
                    (unknownNode 1000)
                    "An unknown admission target is rejected."

            testCase "identities far apart resolve, and the gaps between them stay unknown"
            <| fun _ ->
                let table = Table.create (sparseFixture ())
                let length = number table 7 3. "px"
                Expect.equal (admit table 1000 length) length "A choice reaches its terminal through a distant alias."
                Expect.equal (number table 1000 3. "px") length "A number created at the choice resolves the same terminal."
                Expect.equal (admit table 1000 (token "auto")).Text "auto" "A keyword child of the choice is admitted."

                Expect.equal (failure (fun () -> admit table 1000 (number table 7 -3. "px"))) rangeExceeded "The distant alias keeps its lower bound."

                for id in [ 0; 8; 41; 123457 ] do
                    Expect.equal (failure (fun () -> opaque table id "x")) (unknownNode id) "An identity between or beyond the nodes is unknown."

            testCase "a gap inside consecutive identities stays unknown"
            <| fun _ ->
                let table =
                    Table.create
                        [|
                            { node 0 0 [||] with Text = "length" }
                            { node 1 2 [||] with Target = 0 }
                            { node 2 2 [||] with Target = 4 }
                            { node 4 2 [||] with Target = 1 }
                        |]

                let length = number table 0 3. "px"
                Expect.equal (admit table 2 length) length "References across the gap resolve."

                for id in [ 3; 5 ] do
                    Expect.equal
                        (failure (fun () -> opaque table id "x"))
                        (unknownNode id)
                        "The gap and the identity after the last node are unknown."

            testCase "resolution is independent of the order of the input nodes"
            <| fun _ ->
                let table = Table.create (Array.rev (fixture ()))
                let length = number table 0 42. "px"
                Expect.equal (admit table 19 length).Text "42px" "A bounded choice resolves its branches."
                Expect.equal (construct table 10 [| Some length |]).Text "fit-content(42px)" "A function resolves its child."

                Expect.equal
                    (construct table 6 [| Some (token "auto"); Some length |]).Text
                    "auto 42px"
                    "A sequence resolves its children in grammar order."

                rejects (fun () -> admit table 3 (number table 0 101. "px") |> ignore)
        ]
