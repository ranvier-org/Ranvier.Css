module Build.Program

open System
open System.IO
open Ranvier.Build
open Ranvier.Build.Recipes
open Ranvier.Build.Tui

module Spec =
    let root = Directory.GetCurrentDirectory ()

    let sources =
        [
            "src/Ranvier.Css/Ranvier.Css.fsproj"
            "src/Ranvier.Css.Bindings/Ranvier.Css.Bindings.fsproj"
            "src/Ranvier.Css.Package/Ranvier.Css.Package.fsproj"
            "src/Ranvier.Css.Build/Ranvier.Css.Build.fsproj"
            "src/Ranvier.Css.View/Ranvier.Css.View.fsproj"
            "src/Ranvier.Css.Dom/Ranvier.Css.Dom.fsproj"
            "src/Fable.Ranvier.Css.Dom/Fable.Ranvier.Css.Dom.fsproj"
        ]

    let compileTool = "tools/Ranvier.Css.Compile/Ranvier.Css.Compile.fsproj"

    let tools =
        [ "tools/Ranvier.Css.Generate/Ranvier.Css.Generate.fsproj"; compileTool ]

    let packed = sources @ [ compileTool ]

    let rec files dir =
        seq {
            let skip =
                set
                    [
                        "bin"
                        "obj"
                        "out"
                        "output"
                        "node_modules"
                        "fable_modules"
                        ".git"
                        ".artifacts"
                    ]

            yield! Directory.GetFiles (dir, "*.fs")

            for child in Directory.GetDirectories (dir) do
                let rel = Path.GetRelativePath(root, child).Replace('\\', '/')

                if
                    not (skip.Contains (Path.GetFileName child))
                    && rel <> "src/Ranvier.Css.Bindings/Generated"
                then
                    yield! files child
        }

module Options =
    let group =
        Opt.choices
            "--group"
            ([ "all"; "dotnet"; "bindings"; "assets"; "browser" ]
             |> List.map (fun g -> g, g))
        |> Opt.def "all"

    let withBrowser = Opt.flag "--with-browser"

    let ranvierRoot =
        Opt.string "--ranvier-root"
        |> Opt.def (Path.GetFullPath ("../Ranvier.View", Spec.root))

    let watch = Opt.flag "--watch"

module Stages =
    let restoreTools = Dotnet.Stages.restoreToolsIsolated Spec.root

    let restore =
        Dotnet.Stages.restore
            {
                Root = Spec.root
                Solution = "Ranvier.Css.slnx"
                IsolateTools = true
            }

    let npmCommand (args: string list) =
        if OperatingSystem.IsWindows () then
            cmd $"cmd.exe /d /c npm {args}"
        else
            cmd $"npm {args}"

    let npm =
        stage "restore npm dependencies" {
            for directory in [ "tools/Ranvier.Css.Generate"; "tools/Ranvier.Css.Import" ] do
                npmCommand [ "ci"; "--prefix"; directory; "--ignore-scripts" ]
        }
        |> Stage.whenNot Dotnet.Opts.quick "--quick enabled"

    let buildProjects projects =
        Dotnet.Stages.build
            {
                Projects = projects
                ExtraArgs = [ "-m:1"; "--no-restore" ]
            }

    let build = buildProjects Spec.sources
    let tools = buildProjects Spec.tools
    let packedTool = buildProjects [ Spec.compileTool ]

    let formatWith (check: Input<bool>) =
        stage "format F# sources" {
            let! dry = check

            proc {
                let files =
                    Spec.files Spec.root
                    |> Seq.map (fun p -> Path.GetRelativePath (Spec.root, p))
                    |> List.ofSeq

                let args = if dry then [ "--check" ] else []

                for batch in List.chunkBySize 90 files do
                    do! cmd $"dotnet fantomas {args} {batch}" |> Proc.run
            }
        }

    let format = formatWith Dotnet.Opts.dryFormat

    let fetchSpecs =
        stage "verify pinned CSS specifications" { cmd $"node tools/Ranvier.Css.Generate/fetch-specs.mjs" }

    let scripts =
        stage "test workflow and compiler rejection helpers" {
            cmd $"node --test .github/scripts/contrib.test.cjs tools/Ranvier.Css.Generate/compiler-rejections.test.mjs"
        }

    let dotnet =
        stage "test specification model and source extraction" {
            cmd $"dotnet test tests/Ranvier.Css.Spec.Tests -c Release --no-restore -m:1"
            cmd $"dotnet build tests/Ranvier.Css.Compile.Tests/Fixtures/App/App.fsproj -c Release -m:1"
            cmd $"dotnet test tests/Ranvier.Css.Compile.Tests -c Release --no-restore -m:1"
        }

    let bindings =
        stage "verify generated bindings and type safety" { cmd $"node tools/Ranvier.Css.Generate/verify-bindings.mjs" }

    let assets =
        stage "verify CSS assets, utilities, documentation and imports" {
            cmd $"node tools/Ranvier.Css.Generate/verify-assets.mjs"
            cmd $"dotnet build examples/Ranvier.Css.Utilities.Example -c Release -m:1 --no-restore"

            cmd
                $"dotnet run --project tools/Ranvier.Css.Compile -c Release --no-build -- --project examples/Ranvier.Css.Utilities.Example/Ranvier.Css.Utilities.Example.fsproj --output examples/Ranvier.Css.Utilities.Example/out --single app.css --no-content-hash --public-path ."

            cmd $"dotnet run --project examples/Ranvier.Css.Utilities.Example -c Release --no-build"
            cmd $"node tools/Ranvier.Css.Generate/verify-utilities.mjs"
            cmd $"node docs/samples/css/verify.mjs"
            cmd $"node --test tools/Ranvier.Css.Import/import.test.mjs"
            cmd $"node tools/Ranvier.Css.Import/verify-import.mjs"
        }

    let installBrowser =
        stage "install Chromium" {
            npmCommand
                [
                    "exec"
                    "--prefix"
                    "tools/Ranvier.Css.Generate"
                    "--"
                    "playwright"
                    "install"
                    "--with-deps"
                    "chromium"
                ]
        }

    let compile =
        stage "compile browser checks with fickl" {
            cmd
                $"dotnet fickl tests/Ranvier.Css.Browser.Tests/Ranvier.Css.Browser.Tests.fsproj -o tools/Ranvier.Css.Generate/out/browser -c Release --noCache"
        }

    let browser =
        stage "verify DOM and Chromium" {
            compile
            cmd $"node tools/Ranvier.Css.Generate/verify-browser.mjs"
            cmd $"node tools/Ranvier.Css.Generate/verify-chromium.mjs"
        }

    let testsWith (group: Input<string>) : Stage =
        stage "CSS checks" {
            let! group = group
            and! quick = Dotnet.Opts.quick
            scripts

            stage "specification inputs" {
                when' (
                    group = "all"
                    || group = "dotnet"
                    || group = "bindings"
                )

                fetchSpecs
            }

            stage "dotnet" {
                when' (group = "all" || group = "dotnet")
                dotnet
            }

            stage "bindings" {
                when' (group = "all" || group = "bindings")
                bindings
            }

            stage "assets" {
                when' (group = "all" || group = "assets")
                assets
            }

            stage "browser" {
                when' (group = "all" || group = "browser")

                stage "install when needed" {
                    when' (not quick)
                    installBrowser
                }

                browser
            }
        }
        |> Stage.whenNot Dotnet.Opts.skipTests "--skip-tests enabled"

    let tests = testsWith Options.group
    let allTests = testsWith (Input.ret "all")

    let pack =
        stage "pack CSS libraries and extractor tool" {
            let! cfg = Dotnet.Opts.configuration

            proc {
                let feed = Path.Combine (Spec.root, "bin")

                if Directory.Exists feed then
                    for pattern in [ "*.nupkg"; "*.snupkg" ] do
                        for file in Directory.GetFiles (feed, pattern) do
                            File.Delete file
            }

            for project in Spec.packed do
                cmd $"dotnet pack {project} -c {cfg} -o bin"
        }

    let publish =
        Cohort.Stages.nugetPush
            {
                Glob = "bin/*.nupkg"
                SourceUrl = "https://api.nuget.org/v3/index.json"
            }

    let packTracedDom =
        stage "pack traced CSS adapter dependency cohort" {
            cmd $"dotnet pack src/Ranvier.Css/Ranvier.Css.fsproj -c Release -p:RanvierTrace=true -o bin"
            cmd $"dotnet pack src/Ranvier.Css.Bindings/Ranvier.Css.Bindings.fsproj -c Release -p:RanvierTrace=true -o bin"
            cmd $"dotnet pack src/Ranvier.Css.Package/Ranvier.Css.Package.fsproj -c Release -p:RanvierTrace=true -o bin"
            cmd $"dotnet pack src/Ranvier.Css.Build/Ranvier.Css.Build.fsproj -c Release -p:RanvierTrace=true -o bin"
            cmd $"dotnet pack src/Ranvier.Css.View/Ranvier.Css.View.fsproj -c Release -p:RanvierTrace=true -o bin"
            cmd $"dotnet pack src/Ranvier.Css.Dom/Ranvier.Css.Dom.fsproj -c Release -p:RanvierTrace=true -o bin"
            cmd $"dotnet pack src/Fable.Ranvier.Css.Dom/Fable.Ranvier.Css.Dom.fsproj -c Release -p:RanvierTrace=true -o bin"
        }

    let checkDomPackages =
        stage "restore isolated CSS DOM package consumers" { cmd $"node tools/check-dom-package-consumers.mjs bin" }

    let checkToolPackage =
        stage "install the packed extractor tool and extract with it" { cmd $"node tools/check-tool-package.mjs bin" }


    let local =
        stage "configure sibling Ranvier.View checkout" {
            let! path = Options.ranvierRoot
            let root = Path.GetFullPath (path, Spec.root)

            stage "clone if missing" {
                when' (not (Directory.Exists root))
                cmd $"git clone https://github.com/ranvier-org/Ranvier.View.NET.git {root}"
            }

            proc {
                if not (File.Exists (Path.Combine (root, "src/Ranvier.View/Ranvier.View.fsproj"))) then
                    invalidArg "ranvier-root" "The path is not a Ranvier.View checkout."

                let escaped = Security.SecurityElement.Escape root

                File.WriteAllText (
                    Path.Combine (Spec.root, "Local.Build.props"),
                    $"<Project><PropertyGroup><UseLocalRanvier>true</UseLocalRanvier><RanvierRoot>{escaped}</RanvierRoot></PropertyGroup></Project>"
                )
            }
        }

    let packages =
        stage "configure published packages" {
            proc {
                File.WriteAllText (
                    Path.Combine (Spec.root, "Local.Build.props"),
                    "<Project><PropertyGroup><UseLocalRanvier>false</UseLocalRanvier></PropertyGroup></Project>"
                )
            }
        }

    let optionalBrowser =
        stage "optional Chromium setup" {
            let! enabled = Options.withBrowser
            and! quick = Dotnet.Opts.quick
            when' (enabled && not quick)
            installBrowser
        }

    let docs =
        stage "documentation" {
            let! watching = Options.watch
            let mode = if watching then "watch" else "build"
            cmd $"dotnet run --project docs/docs.fsproj -- {mode}"
        }

[<EntryPoint>]
let main argv =
    runCli argv {
        cliName "build.sh"
        tui
        Release.commands
        description "Ranvier.Css development, validation and releases"
        workdir Spec.root

        command "constructor-coverage" {
            stage "report constructor coverage" {
                let! mode = Arg.stringOption "mode"
                and! names = Arg.stringOption "types"
                let args = Option.toList mode @ Option.toList names
                cmd $"dotnet run -c Release --project tools/Ranvier.Css.Generate -- constructor-coverage {args}"
            }
        }

        command "xml-doc-audit" {
            stage "audit XML documentation" {
                let! files = Arg.strings "paths"

                and! selected =
                    [ "--compiler"; "--check"; "--include-generated"; "--docs" ]
                    |> Input.traverse (fun flag ->
                        Opt.flag flag
                        |> Input.map (fun enabled -> if enabled then Some flag else None))

                and! against = Opt.stringOption "--against"
                let options = List.choose id selected

                let baseline =
                    against
                    |> Option.map (fun value -> [ "--against"; value ])
                    |> Option.defaultValue []

                cmd $"dotnet run -c Release --project tools/XmlDocAudit -- {options} {baseline} {files}"
            }
        }

        command "tools" {
            description "Restore pinned tools individually to avoid SDK tool-metadata collisions on fresh runners"
            Stages.restoreTools
        }

        command "dev" {
            description "Set up dependencies and switch between published and sibling Ranvier references"

            command "setup" {
                description "Restore .NET tools, projects and pinned npm inputs (--with-browser to install Chromium)"
                Stages.restore
                Stages.npm
                Stages.optionalBrowser
            }

            command "local" {
                description "Clone Ranvier if missing and configure local project references"
                Stages.local
                Stages.restore
            }

            command "packages" {
                description "Switch back to pinned published Ranvier dependencies"
                Stages.packages
                Stages.restore
            }
        }

        command "build" {
            description "Build the CSS libraries and tools in dependency order"
            Stages.restore
            Stages.build
            Stages.tools
        }

        command "test" {
            alias "tests"
            description "Run CSS checks; --group selects a CI shard (default: all)"
            Stages.restore
            Stages.npm
            Stages.build
            Stages.tools
            Stages.tests
        }

        command "ci" {
            description "Run the complete CI gates locally and pack the validated libraries"
            Stages.restore
            Stages.npm
            Stages.formatWith (Input.ret true)
            Stages.build
            Stages.tools
            Stages.allTests
            Stages.pack
            Stages.checkToolPackage
            Stages.packTracedDom
            Stages.checkDomPackages
        }

        command "compile" {
            description "Compile CSS browser checks to JavaScript with fickl"
            Stages.restore
            Stages.compile
        }

        command "format" {
            description "Format source files (--dry-format to check); generated bindings are excluded"
            Stages.restore
            Stages.format
        }

        command "pack" {
            description "Build and pack CSS libraries with Fable sources and the extractor tool, then check the packages"
            Stages.restore
            Stages.build
            Stages.packedTool
            Stages.pack
            Stages.checkToolPackage
            Stages.packTracedDom
            Stages.checkDomPackages
        }

        command "publish" {
            description "Validate all CSS gates and publish (--dry-publish to skip upload)"
            Stages.restore
            Stages.npm
            Stages.build
            Stages.tools
            Stages.allTests
            Stages.pack
            Stages.checkToolPackage
            Stages.packTracedDom
            Stages.checkDomPackages
            Stages.publish
        }

        command "docs" {
            description "Build documentation (--watch to serve it)"
            Stages.restore
            Stages.docs
        }

        command "bump" {
            description "Calculate release versions with ShipIt in local mode"
            ShipIt.Stages.bumpLocal Spec.root
        }

        ShipIt.Commands.shipit Spec.root
    }
