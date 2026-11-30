module Ranvier.Css.Spec.ViewTests

open Expecto
open Ranvier
open Ranvier.Css
open Ranvier.Css.View
open Ranvier.View

let private readAttribute (definition: Component<'a>) name (instance: 'a) =
    match definition.Root with
    | ElementNode (_, _, _, slots, _, _, _) ->
        let slot =
            slots
            |> Array.find (fun slot ->
                match slot.Target with
                | AttributeTarget attribute -> attribute = name
                | _ -> false)

        slot.Read.Invoke (box instance)
        |> unbox<string option>
    | _ -> failtest "Expected element"

/// <summary>SSR style identity, current reactive values, and emitted asset references.</summary>
let tests =
    testList
        "CSS View integration"
        [
            testCase "SSR renders generated classes and current variable values"
            <| fun _ ->
                let style =
                    Style.create
                        [
                            Style.dynamic "width" (fun (width: float) -> Declaration.create "width" (string width + "px"))
                        ]

                let component =
                    Component.define (fun _ width -> width) (fun t -> t.element (HtmlTag "div") (CssView.apply t.Attrs style) [||])

                let html = Server.render Server.Options.defaults component 42.0
                Expect.stringContains html style.Definition.ClassName "Shared class identity"
                Expect.stringContains html "42px" "SSR current value"
                Expect.stringContains html "style=\"--r-" "Custom-property attribute"
            testCase "class and style slots evaluate their own readers in source order"
            <| fun _ ->
                let calls = ResizeArray<string>()

                let gate name enabled instance =
                    calls.Add name
                    enabled instance

                let dynamic name =
                    Style.dynamic name (fun instance ->
                        calls.Add name

                        if instance < 0 then
                            failwith name

                        Declaration.create name "red")

                let gated =
                    Style.create
                        [
                            Style.whenActive (gate "outer" ((<>) 0)) [ Style.whenActive (gate "inner" (fun _ -> true)) [ dynamic "color" ] ]
                        ]

                let fixedStyle = Style.create [ dynamic "background" ]

                let inlineValues _ =
                    calls.Add "inline"
                    [ Declaration.important (Declaration.create "color" "blue") ]

                let definition =
                    Component.define (fun _ (n: int) -> n) (fun t ->
                        t.element
                            (HtmlTag "div")
                            (CssView.partsWithInline [ "extra"; gated.Definition.ClassName; "extra" ] [ gated; fixedStyle ] inlineValues)
                            [||])

                let read = readAttribute definition

                Expect.equal
                    (read "class" 1)
                    (Some (
                        String.concat
                            " "
                            [
                                "extra"
                                gated.Definition.ClassName
                                gated.Definition.ClassName + "-g0"
                                gated.Definition.ClassName + "-g1"
                                fixedStyle.Definition.ClassName
                            ]
                    ))
                    "First occurrence wins"

                Expect.equal (List.ofSeq calls) [ "outer"; "inner" ] "Classes only read gates"
                calls.Clear ()

                let variable (style: Styled<int>) =
                    "--" + style.Definition.ClassName + "-1: red;"

                Expect.equal
                    (read "style" 1)
                    (Some (String.concat " " [ variable gated; variable fixedStyle; "color: blue !important;" ]))
                    "Inline declarations follow both styles"

                Expect.equal (List.ofSeq calls) [ "outer"; "inner"; "color"; "background"; "inline" ] "Active reader order"
                calls.Clear ()
                read "style" 0 |> ignore
                Expect.equal (List.ofSeq calls) [ "outer"; "background"; "inline" ] "Inactive ancestors skip nested readers"
                calls.Clear ()
                Expect.throws (fun () -> read "style" -1 |> ignore) "The first failing reader aborts the slot"
                Expect.equal (List.ofSeq calls) [ "outer"; "inner"; "color" ] "Later styles and inline declarations stay unread"
            testCase "an empty dynamic style attribute stays present"
            <| fun _ ->
                let definition =
                    Component.define (fun _ () -> ()) (fun t -> t.element (HtmlTag "div") (CssView.partsWithInline [] [] (fun () -> [])) [||])

                Expect.equal (readAttribute definition "style" ()) (Some "") "Empty attribute text"
            testCase "SSR asset references preserve dependency order without duplicate links"
            <| fun _ ->
                let shell =
                    CssView.withStylesheets [ "/assets/reset.css"; "/assets/card.css"; "/assets/reset.css" ] Server.DocumentShell.defaults

                Expect.equal shell.Stylesheets [ "/assets/reset.css"; "/assets/card.css" ] "Ordered asset references"
        ]
