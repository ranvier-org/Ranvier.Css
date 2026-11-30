module Ranvier.Css.Tests.RuntimeBoundaryCases

open System
open Ranvier.Css
open Ranvier.Css.Spec

let exponents () =
    let dimension exponent =
        { NumericSemantics.number with
            Exponents = Map.ofList [ NumericDimension.Length, exponent ]
        }

    let limits =
        [
            Int32.MinValue
            Int32.MinValue + 1
            -1
            0
            1
            Int32.MaxValue - 1
            Int32.MaxValue
        ]

    let verify exact result =
        let expected =
            if
                exact < int64 Int32.MinValue
                || exact > int64 Int32.MaxValue
            then
                None
            else
                Some (int exact)

        let actual =
            result
            |> Result.toOption
            |> Option.map (fun value ->
                value.Exponents
                |> Map.tryFind NumericDimension.Length
                |> Option.defaultValue 0)

        if actual <> expected then
            failwithf "Exponent %A produced %A, expected %A" exact actual expected

    for a in limits do
        for b in limits do
            verify (int64 a + int64 b) (NumericSemantics.multiply (dimension a) (dimension b))
            verify (int64 a - int64 b) (NumericSemantics.divide (dimension a) (dimension b))

        let inverse =
            try
                Ok (NumericSemantics.invert (dimension a))
            with :? InvalidOperationException ->
                Error ()

        verify (-(int64 a)) inverse

    let percent =
        { dimension Int32.MaxValue with
            Exponents = Map.ofList [ NumericDimension.Length, Int32.MaxValue; NumericDimension.Percent, 1 ]
        }

    let hinted = NumericSemantics.percentage (Some NumericDimension.Length)

    if
        NumericSemantics.multiply percent hinted
        |> Result.isOk
    then
        failwith "Percentage hint overflow was accepted."

let declarations () =
    let variable: CustomProperty<unit> = CustomProperty.create "--é"
    let value = Value.unsafeFromTokens "red"

    if
        CustomProperty.declaration variable value
        <> Declaration.create "--é" "red"
        || Value.render (CustomProperty.reference variable)
           <> "var(--é)"
    then
        failwith "Custom property round-trip failed."

    for token, expected in [ " \t\r\n\finherit\r", true; "inherit\u00a0", false; "\u00a0inherit", false ] do
        if
            Declaration.isCssWide (Declaration.create "color" token)
            <> expected
        then
            failwithf "Wrong CSS-wide classification for %A" token
