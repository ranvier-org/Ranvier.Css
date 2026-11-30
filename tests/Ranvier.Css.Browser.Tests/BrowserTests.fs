module Ranvier.Css.BrowserTests

open Fable.Core
open Ranvier
open Ranvier.Css
open Ranvier.Css.View
open Ranvier.Dom
open Ranvier.View
open Ranvier.View.Dom
open Ranvier.View.Dom.Scheduling
open Ranvier.View.Dsl

[<Emit("document.createElement('div')")>]
let private createHost () : HTMLElement = jsNative

[<Emit("document.body.appendChild($0)")>]
let private attach (host: HTMLElement) : unit = jsNative

[<Emit("$0.remove()")>]
let private remove (host: HTMLElement) : unit = jsNative

[<Emit("getComputedStyle($0).width")>]
let private computedWidth (element: HTMLElement) : string = jsNative

[<Emit("getComputedStyle($0).color")>]
let private computedColor (element: HTMLElement) : string = jsNative

[<Emit("getComputedStyle(document.documentElement).color")>]
let private initialColor () : string = jsNative

[<Emit("$0.style.color = 'rgb(255, 0, 0)'")>]
let private red (element: HTMLElement) : unit = jsNative

[<Emit("!document.defaultView.navigator.userAgent.includes('jsdom')")>]
let private browserEngine () : bool = jsNative

[<Emit("$0.querySelector($1)")>]
let private find (host: HTMLElement) (selector: string) : HTMLElement = jsNative

[<Emit("$0.style.getPropertyValue($1)")>]
let private variableValue (element: HTMLElement) (name: string) : string = jsNative

[<Emit("getComputedStyle($0).getPropertyValue($1).trim()")>]
let private computedVariable (element: HTMLElement) (name: string) : string = jsNative

[<Emit("$0.getAttribute('class')")>]
let private classes (element: HTMLElement) : string = jsNative

[<Emit("document.querySelectorAll('style').length")>]
let private styleCount () : int = jsNative

type private UtilityState =
    {
        Enabled: Signal<bool>
        Width: Signal<float>
        Classes: Signal<string>
    }

let private gatedApplication onGateRead onValueRead =
    utility {
        Css.width (Css.px 12.)

        whenActive (fun (state: UtilityState) ->
            onGateRead ()
            state.Enabled.Value) {
            Css.width (fun (state: UtilityState) ->
                onValueRead ()
                Css.px state.Width.Value)
        }
    }

/// <summary>A reader on the element carrying its variable and a reader on a <c>.inner</c> descendant.</summary>
let private scopedStyle () : Styled<Signal<float>> =
    let color =
        Style.dynamic "color" (fun (current: Signal<float>) -> Declaration.create "color" (if current.Value < 100. then "red" else "blue"))

    Style.create
        [
            Style.dynamic "width" (fun (current: Signal<float>) -> Css.width (Css.px current.Value))
            Style.nest
                " .inner"
                [
                    Style.dynamic "width" (fun (current: Signal<float>) -> Css.width (Css.px (current.Value / 2.)))
                ]
            Style.nest " " [ Style.nest ".child" [ color ] ]
            Style.nest " .joined" [ color ]
        ]

/// <summary>Static stylesheet fixture loaded before mounting; dynamic readers are not evaluated.</summary>
let cssText () =
    let fixture: Styled<unit> =
        Style.create [ Style.dynamic "width" (fun () -> Declaration.create "width" "0px") ]

    let application = gatedApplication ignore ignore

    Stylesheet.render (
        fixture.Definition.Rules
        @ application.Definition.Rules
        @ (scopedStyle ()).Definition.Rules
    )

/// <summary>Executes a real DOM mount, reactive update, and disposal under both template commit modes.</summary>
let run () =
    Ranvier.Css.Tests.RuntimeBoundaryCases.exponents ()
    Ranvier.Css.Tests.RuntimeBoundaryCases.declarations ()

    let calculatedWidth =
        Css.width (CssValue.LengthPercentage.calc (Css.percent 100. - Css.rem 2.))
        |> Declaration.render

    if calculatedWidth <> "width: calc(100% - 2rem);" then
        failwith "Portable expression serialization changed."

    let minimum =
        Css.width (CssValue.LengthPercentage.calc (Css.min (Css.percent 100., Css.px 960.)))
        |> Declaration.render

    if minimum <> "width: min(100%, 960px);" then
        failwith "Portable mixed-function typing changed."

    if CssValue.render CssValue.Color.red <> "red" then
        failwith "Keyword canonical storage changed."

    let canonicalAngle =
        Css.rotate (CssValue.Angle.calc (Css.deg 30. + Css.deg 15.))
        |> Declaration.render

    if canonicalAngle <> "rotate: calc(30deg + 15deg);" then
        failwith "Portable canonical angle bridge changed."

    for actual, expected in
        [
            CssValue.render (CssValue.Number.calc (Css.number 1. + Css.number 2.)), "calc(1 + 2)"
            CssValue.render (CssValue.Integer.calc (Css.number 1.5)), "calc(1.5)"
            CssValue.render (CssValue.LengthPercentage.calc (Css.px 10. + Css.percent 50.)), "calc(10px + 50%)"
        ] do
        if actual <> expected then
            failwith "Portable canonical numeric value bridge changed."

    let gap = CssValue.Length.variableWithFallback "--portable-gap" (Css.px 8.)

    let reference =
        Css.width (CssValue.Length.calc (gap + Css.px 2.))
        |> Declaration.render

    if
        reference
        <> "width: calc(var(--portable-gap, 8px) + 2px);"
    then
        failwithf "Portable variable fallback changed: %s" reference

    for number, expected in
        [
            0.0, "0"
            -0.0, "0"
            0.5, "0.5"
            1e-6, "0.000001"
            1e-7, "1e-7"
            1e20, "100000000000000000000"
            1e21, "1e21"
            System.Double.Epsilon, "5e-324"
        ] do
        if
            (Generated.number number "" |> Value.render)
            <> expected
        then
            failwithf "Nonportable number %A" number

    for actual, expected in
        [
            Css.color (Css.rgb (Css.number 255., Css.percent 50., CssValue.Color.none, alpha = Css.number 0.5))
            |> Declaration.render,
            "color: rgb(255 50% none / 0.5);"
            CssValue.render (Css.oklch (Css.percent 59.69, Css.number 0.156, Css.deg 49.77, from = CssValue.Color.red)),
            "oklch(from red 59.69% 0.156 49.77deg)"
            CssValue.render (CssValue.Color.hsl (Css.deg 120.) (Css.percent 50.) (Css.percent 25.) None None), "hsl(120deg 50% 25%)"
            CssValue.render (Css.colorMix [ CssValue.Color.red, Some (Css.percent 40.); Css.hex "00f", None ]), "color-mix(red 40%, #00f)"
            CssValue.render (Css.lightDark (CssValue.Color.white, Css.hex "#111111")), "light-dark(white, #111111)"
            Css.filter (Css.blur (Css.px 4.))
            |> Declaration.render,
            "filter: blur(4px);"
            CssValue.render (Css.dropShadow ([ Css.px 2.; Css.px 4. ], color = CssValue.Color.black)), "drop-shadow(black 2px 4px)"
            Css.transform (Css.translate3d (Css.px 1., Css.percent 2., Css.px 3.))
            |> Declaration.render,
            "transform: translate3d(1px, 2%, 3px);"
            CssValue.render (CssValue.Values.TransformFunction.translate (Css.px 10.) None), "translate(10px)"
            CssValue.render (Css.polygon [ Css.percent 0., Css.percent 0.; Css.percent 100., Css.percent 0. ]), "polygon(0% 0%, 100% 0%)"
            CssValue.render (Css.cubicBezier (Css.number 0.25, Css.number 0.1, Css.number 0.25, Css.number 1.)), "cubic-bezier(0.25, 0.1, 0.25, 1)"
            Css.listStyleImage (CssValue.UrlToken.create "a b.png")
            |> Declaration.render,
            "list-style-image: url(a\\ b.png);"
            CssValue.render (CssValue.HashToken.create "main"), "#main"
            CssValue.render (Css.hueRotate CssValue.Zero.value), "hue-rotate(0)"
            CssValue.render (CssValue.VoiceVolume.Decibel.Value.create -6.), "-6dB"
        ] do
        if actual <> expected then
            failwithf "Portable function construction changed: %s" actual

    let rejectedHex =
        try
            Css.hex "#12345" |> ignore
            false
        with :? System.ArgumentException ->
            true

    if not rejectedHex then
        failwith "Portable hex color validation changed."

    for mode in
        [
            SynchronousCommits
            QueuedCommits (CollectAndContinue, fun action -> action ())
        ] do
        use graph = new Graph ()
        let host = createHost ()
        attach host
        let mutable signal: Signal<float> = Unchecked.defaultof<_>
        let mutable reads = 0

        let style =
            styled {
                yield
                    Css.width (fun (current: Signal<float>) ->
                        reads <- reads + 1
                        CssValue.Length.calc (Css.px current.Value + Css.px 2.))
            }

        let definition =
            Component.define
                (fun _ () ->
                    signal <- Api.createSignal 42.0
                    signal)
                (fun t -> t.element (HtmlTag "div") (CssView.apply t.Attrs style) [||])

        let before = Stylesheet.render style.Definition.Rules
        let sheets = styleCount ()

        let mounted =
            Mounting.mountWith mode graph None (fun errors -> failwithf "%A" errors) host None (fun context ->
                Program.run (Component.render definition ()) context.Backend)

        mounted.Flush ()
        let element = find host ("." + style.Definition.ClassName)
        let variable = "--" + style.Definition.ClassName + "-1"

        if
            variableValue element variable
            <> "calc(42px + 2px)"
        then
            failwith "Initial CSS variable is missing."

        if
            browserEngine ()
            && computedWidth element <> "44px"
        then
            failwith "Native CSS did not resolve the initial variable."

        graph.Run (fun () -> signal.Value <- 84.0)
        mounted.Flush ()

        if
            variableValue element variable
            <> "calc(84px + 2px)"
        then
            failwith "Signal update did not update the CSS variable."

        if
            browserEngine ()
            && computedWidth element <> "86px"
        then
            failwith "Native CSS did not resolve the updated variable."

        if classes element <> style.Definition.ClassName then
            failwith "Signal update changed class identity."

        if
            Stylesheet.render style.Definition.Rules <> before
            || styleCount () <> sheets
        then
            failwith "Reactive update changed stylesheet rules."

        mounted.Dispose ()
        let disposedReads = reads
        graph.Run (fun () -> signal.Value <- 126.0)

        if reads <> disposedReads then
            failwith "Disposed CSS binding still reads the signal."

        remove host
        let scopedHost = createHost ()
        attach scopedHost
        let mutable scopedWidth: Signal<float> = Unchecked.defaultof<_>
        let scoped = scopedStyle ()

        let scopedComponent =
            Component.define
                (fun _ () ->
                    scopedWidth <- Api.createSignal 80.0
                    scopedWidth)
                (fun t ->
                    t.element
                        (HtmlTag "div")
                        (CssView.apply t.Attrs scoped)
                        [|
                            t.element (HtmlTag "div") [| t.Attrs.className "inner child" |] [||]
                            t.element (HtmlTag "div") [| t.Attrs.className "joined" |] [||]
                        |])

        let scopedMount =
            Mounting.mountWith mode graph None (fun errors -> failwithf "%A" errors) scopedHost None (fun context ->
                Program.run (Component.render scopedComponent ()) context.Backend)

        scopedMount.Flush ()
        let outer = find scopedHost ("." + scoped.Definition.ClassName)
        let inner = find scopedHost ".inner"
        let joined = find scopedHost ".joined"

        let checkColors expected =
            for element in [ inner; joined ] do
                if computedColor element <> expected then
                    failwithf "Expected descendant color %s, got %s" expected (computedColor element)

        let own = "--" + scoped.Definition.ClassName + "-1"
        let inherited = "--" + scoped.Definition.ClassName + "-2"

        if browserEngine () then
            if
                computedWidth outer <> "80px"
                || computedWidth inner <> "40px"
            then
                failwith "Native CSS did not resolve the element and descendant reader widths."

            checkColors "rgb(255, 0, 0)"

            if computedVariable inner own <> "" then
                failwith "A descendant inherited a reader property registered for its own element."

            if computedVariable inner inherited <> "40px" then
                failwith "A reader property read by a descendant did not reach it."

        graph.Run (fun () -> scopedWidth.Value <- 120.0)
        scopedMount.Flush ()

        if
            browserEngine ()
            && (computedWidth outer <> "120px"
                || computedWidth inner <> "60px")
        then
            failwith "Native CSS did not resolve the updated element and descendant reader widths."

        if browserEngine () then
            checkColors "rgb(0, 0, 255)"

        scopedMount.Dispose ()
        remove scopedHost
        let inlineHost = createHost ()
        attach inlineHost
        red inlineHost
        let mutable wideSignal: Signal<bool> = Unchecked.defaultof<_>

        let inlineComponent =
            Component.define
                (fun _ () ->
                    wideSignal <- Api.createSignal true
                    wideSignal)
                (fun t ->
                    t.element
                        (HtmlTag "div")
                        [|
                            CssView.inlineStyle t.Attrs (fun (signal: Signal<bool>) ->
                                [
                                    if signal.Value then
                                        Css.color CssValue.initial
                                    else
                                        Css.color CssValue.inherit'
                                ])
                        |]
                        [||])

        let inlineMount =
            Mounting.mountWith mode graph None (fun errors -> failwithf "%A" errors) inlineHost None (fun context ->
                Program.run (Component.render inlineComponent ()) context.Backend)

        inlineMount.Flush ()
        let inlineElement = find inlineHost "div"

        if
            browserEngine ()
            && computedColor inlineElement <> initialColor ()
        then
            failwith "Inline initial keyword inherited the parent color."

        graph.Run (fun () -> wideSignal.Value <- false)
        inlineMount.Flush ()

        if
            browserEngine ()
            && computedColor inlineElement
               <> computedColor inlineHost
        then
            failwith "Inline inherit keyword did not inherit the parent."

        inlineMount.Dispose ()
        remove inlineHost

        let utilityHost = createHost ()
        attach utilityHost
        let mutable state: UtilityState = Unchecked.defaultof<_>
        let mutable gateReads = 0
        let mutable valueReads = 0

        let application =
            gatedApplication (fun () -> gateReads <- gateReads + 1) (fun () -> valueReads <- valueReads + 1)

        if gateReads <> 0 || valueReads <> 0 then
            failwith "Compiling utility alternatives evaluated application state."

        let utilityComponent =
            Component.define
                (fun _ () ->
                    state <-
                        {
                            Enabled = Api.createSignal false
                            Width = Api.createSignal 24.
                            Classes = Api.createSignal "manual"
                        }

                    state)
                (fun _ ->
                    div (
                        Array.append
                            [|
                                div.attribute ("class", fun (state: UtilityState) -> Some state.Classes.Value)
                            |]
                            (styles { application })
                    ) {
                        "Conditional utility"
                    })

        let utilityRules = Stylesheet.render application.Definition.Rules
        let utilitySheets = styleCount ()

        let utilityMount =
            Mounting.mountWith mode graph None (fun errors -> failwithf "%A" errors) utilityHost None (fun context ->
                Program.run (Component.render utilityComponent ()) context.Backend)

        utilityMount.Flush ()
        let utilityElement = find utilityHost ("." + application.Definition.ClassName)
        let utilityVariable = "--" + application.Definition.ClassName + "-1"

        if
            classes utilityElement
            <> "manual " + application.Definition.ClassName
        then
            failwith "An inactive utility retained an application gate class."

        if
            variableValue utilityElement utilityVariable <> ""
            || valueReads <> 0
        then
            failwith "An inactive utility evaluated or emitted its value reader."

        if
            browserEngine ()
            && computedWidth utilityElement <> "12px"
        then
            failwith "An inactive utility did not retain its fixed fallback width."

        graph.Run (fun () -> state.Width.Value <- 36.)
        utilityMount.Flush ()

        if valueReads <> 0 then
            failwith "An inactive utility subscribed to its value signal."

        graph.Run (fun () -> state.Enabled.Value <- true)
        utilityMount.Flush ()

        if
            classes utilityElement
            <> "manual "
               + application.Definition.ClassName
               + " "
               + application.Definition.ClassName
               + "-g0"
        then
            failwith "Utility activation did not select its precompiled gate class."

        if
            variableValue utilityElement utilityVariable
            <> "36px"
        then
            failwith "Utility activation did not read the current value."

        if
            browserEngine ()
            && computedWidth utilityElement <> "36px"
        then
            failwith "Native CSS did not resolve the gated utility width."

        graph.Run (fun () -> state.Width.Value <- 48.)
        utilityMount.Flush ()

        if
            variableValue utilityElement utilityVariable
            <> "48px"
        then
            failwith "An active utility did not track its value signal."

        if
            browserEngine ()
            && computedWidth utilityElement <> "48px"
        then
            failwith "Native CSS did not resolve the updated gated width."

        graph.Run (fun () -> state.Classes.Value <- "updated manual")
        utilityMount.Flush ()

        if
            classes utilityElement
            <> "updated manual "
               + application.Definition.ClassName
               + " "
               + application.Definition.ClassName
               + "-g0"
        then
            failwith "Reactive manual classes replaced the utility classes."

        graph.Run (fun () -> state.Enabled.Value <- false)
        utilityMount.Flush ()

        if
            classes utilityElement
            <> "updated manual "
               + application.Definition.ClassName
            || variableValue utilityElement utilityVariable <> ""
        then
            failwith "Utility deactivation retained a gate class or variable."

        if
            browserEngine ()
            && computedWidth utilityElement <> "12px"
        then
            failwith "Native CSS did not restore the fixed utility width."

        let inactiveReads = valueReads
        graph.Run (fun () -> state.Width.Value <- 60.)
        utilityMount.Flush ()

        if valueReads <> inactiveReads then
            failwith "Utility deactivation retained its value subscription."

        if
            styleCount () <> utilitySheets
            || Stylesheet.render application.Definition.Rules
               <> utilityRules
        then
            failwith "Conditional utility updates generated new stylesheet rules."

        utilityMount.Dispose ()
        let disposedGateReads, disposedValueReads = gateReads, valueReads

        graph.Run (fun () ->
            state.Enabled.Value <- true
            state.Width.Value <- 72.
            state.Classes.Value <- "disposed")

        if
            gateReads <> disposedGateReads
            || valueReads <> disposedValueReads
        then
            failwith "Disposed utility bindings retained reactive subscriptions."

        remove utilityHost

    Identity.hash "portable-css-identity"
