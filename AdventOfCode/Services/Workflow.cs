using System.Diagnostics;
using System.Xml;
using System.Xml.Linq;
using AdventOfCode.Shared;

namespace AdventOfCode.Services;

internal static class Workflow {
    /// <summary>
    ///     Initialise a new solver in the today project
    /// </summary>
    public static bool TryInitialiseSolver(PuzzleArguments puzzle, bool isForced, out string targetPath) {
        if (!puzzle.IsValid)
            throw new InvalidOperationException(nameof(puzzle));

        var (project, ext) = puzzle.Language switch {
            PuzzleArguments.Languages.FSharp => ("AdventOfCode.FSharp", "fs"),
            _ => ("AdventOfCode.Today", "cs")
        };

        var templatePath = Path.Combine(GetBasePath("AdventOfCode"), $"Templates/TemplateSolver.{ext}");
        if (!File.Exists(templatePath))
            throw new InvalidOperationException($"Template path not found (tried: {templatePath}");

        var basePath = GetBasePath(project);
        var eventPath = Path.Combine(basePath, puzzle.Event.ToString());
        if (!Directory.Exists(eventPath))
            Directory.CreateDirectory(eventPath);

        var className = $"Day{puzzle.Day}{puzzle.Suffix}";
        targetPath = Path.Combine(eventPath, $"{className}.{ext}");
        if (File.Exists(targetPath)) {
            if (!isForced)
                return false;

            CreateBackupFile(targetPath);
        }

        // rewrite the template contents
        var source = File.ReadAllText(templatePath);
        source = puzzle.Language switch {
            PuzzleArguments.Languages.FSharp => RewriteFSharpTemplate(),
            _ => RewriteCSharpTemplate()
        };

        // write the solver
        File.WriteAllText(targetPath, source);

        // add the solver to the project file
        if (puzzle.Language == PuzzleArguments.Languages.FSharp)
            AddSolverToFSharpProject();

        return true;

        string RewriteCSharpTemplate() {
            return source
                .Replace("namespace AdventOfCode.Templates;", $"namespace AdventOfCode.Today._{puzzle.Event};")
                .Replace("TemplateSolver", className);
        }

        string RewriteFSharpTemplate() {
            return source
                .Replace("namespace AdventOfCode.FSharp", $"namespace AdventOfCode.FSharp._{puzzle.Event}")
                .Replace("TemplateSolver", className);
        }

        // F# projects are ordered, so the files have to be individually listed
        void AddSolverToFSharpProject() {
            var fsprojPath = Path.Combine(basePath, $"{project}.fsproj");
            var fsproj = XDocument.Load(fsprojPath, LoadOptions.PreserveWhitespace);

            // locate the existing compile elements that load the other solvers
            var compileItems = fsproj.Descendants("Compile").ToArray();
            if (compileItems.Length == 0) throw new InvalidOperationException("Failed to add solver to .fsproj");

            // compose the compile element for the new solver
            var newElement = new XElement("Compile", new XAttribute("Include", $"{puzzle.Event}/{className}.{ext}"));

            // sort the new element into the sequence of all items
            var sortedCompileItems = compileItems
                .Union([newElement])
                .OrderBy(x => (string?)x.Attribute("Include"), new FilePathComparer())
                .ToArray();

            // insert the element into the XDocument with matching whitespace
            var neighbour = sortedCompileItems[1 + sortedCompileItems.IndexOf(newElement)];
            var newElements = neighbour.PreviousNode is XText xText
                ? new object?[] { newElement, new XText(xText.Value) }
                : [newElement];
            neighbour.AddBeforeSelf(newElements);

            // write the updated fsproj without <?xml> and preserving whitespace
            var writerSettings = new XmlWriterSettings {
                OmitXmlDeclaration = true,
                Indent = false
            };

            using var writer = XmlWriter.Create(fsprojPath, writerSettings);
            fsproj.Save(writer);
        }
    }

    private static void CreateBackupFile(string targetPath) {
        var backupPath = Path.Combine(Path.GetDirectoryName(targetPath)!,
            $"{Path.GetFileNameWithoutExtension(targetPath)}_{Guid.NewGuid().ToString()[..8]}.txt");
        File.Move(targetPath, backupPath);
    }

    /// <summary>
    ///     Try to locate the first candidate solver source file in the today project
    /// </summary>
    public static bool TryLocateSolver(out string? path, out int? @event, out int? day, out string? suffix) {
        var basePath = GetBasePath("AdventOfCode.Today");
        var candidates = new List<(string path, int @event, int day, string? suffix)>();

        foreach (var directory in Directory.EnumerateDirectories(basePath)) {
            var directoryName = Path.GetFileName(directory);
            if (directoryName.Length != 4 || !int.TryParse(directoryName, out var evt) || evt is < 2015 or > 2099)
                continue;

            foreach (var file in Directory.EnumerateFiles(directory, "*.cs")) {
                var dayMatch = Puzzle.DayPattern.Match(Path.GetFileNameWithoutExtension(file));
                if (dayMatch.Success)
                    candidates.Add((file, evt, Puzzle.GetDay(dayMatch), Puzzle.GetSuffix(dayMatch)));
            }
        }

        switch (candidates.Count) {
            case > 1:
                throw new AmbiguousSolverException([.. candidates.Select(c => c.path)]);

            case 1:
                path = candidates[0].path;
                @event = candidates[0].@event;
                day = candidates[0].day;
                suffix = candidates[0].suffix;
                return true;

            default:
                path = null;
                @event = null;
                day = null;
                suffix = null;
                return false;
        }
    }

    /// <summary>
    ///     Copy a solver to the library, rewriting the namespace in flight
    /// </summary>
    public static bool TryStageFile(string sourcePath, int? @event, bool isForced, out string targetPath) {
        var basePath = GetBasePath();
        var targetDirectory = Path.Combine(basePath, $"AdventOfCode.{@event ?? 2000}");
        var isUsingEventProject = Directory.Exists(targetDirectory);

        // initialise the default directory if not using event project
        if (!isUsingEventProject) {
            var defaultDirectory = Path.Combine(basePath, "AdventOfCode.CSharp");
            targetDirectory = Path.Combine(defaultDirectory, Path.GetFileName(Path.GetDirectoryName(sourcePath))!);

            if (!Directory.Exists(targetDirectory))
                Directory.CreateDirectory(targetDirectory);
        }

        // check the target path for existing files
        targetPath = Path.Combine(targetDirectory, Path.GetFileName(sourcePath));
        if (File.Exists(targetPath)) {
            if (!isForced)
                return false;

            CreateBackupFile(targetPath);
        }

        // rewrite the contents
        var contents = File.ReadAllText(sourcePath);
        contents = contents.Replace("namespace AdventOfCode.Today",
            isUsingEventProject ? "namespace AdventOfCode" : "namespace AdventOfCode.CSharp");

        // write out the file
        File.WriteAllText(targetPath, contents);

        return true;
    }

    public static bool Build() {
        var basePath = GetBasePath();
        var solutionPath = Path.Combine(basePath, "AdventOfCode.Library.slnx");

        var outputPath = Path.GetFullPath(Path.Combine(basePath, "AdventOfCode/Library"));
        if (outputPath.Contains(';') || outputPath.Contains('%'))
            throw new InvalidOperationException($"Unsupported build output path: {outputPath}");

        if (!Directory.Exists(outputPath))
            Directory.CreateDirectory(outputPath);

        if (!Path.EndsInDirectorySeparator(outputPath))
            outputPath += Path.DirectorySeparatorChar;

        var startInfo = new ProcessStartInfo("dotnet") {
            UseShellExecute = false,
            ArgumentList = {
                "publish", solutionPath,
                "--configuration", "Release",
                $"-p:PublishDir={outputPath}",
                "-p:BuildLibrary=true",
                "-p:EnableDynamicLoading=true",
                "-p:DebugType=None",
                "-p:DebugSymbols=false",
                "-p:CopyOutputSymbolsToPublishDirectory=false",
                "-p:GenerateRuntimeConfigurationFiles=false"
            }
        };

        using var process = Process.Start(startInfo) ?? throw new InvalidOperationException("Failed to start dotnet publish");
        process.WaitForExit();

        return process.ExitCode == 0;
    }

    internal static string GetBasePath(string? projectName = null) {
        // use the currently executing image to reliably traverse to the project root folders 
        // app context is typically ./AdventOfCode/bin/Debug/netX.0/
        var rootPath = Path.Combine(AppContext.BaseDirectory, "../../../../");

        // optionally: combine with a project subdirectory
        var path = projectName == null ? rootPath : Path.Combine(rootPath, projectName);

        // ensure the base path exists
        if (!Directory.Exists(path))
            throw new InvalidOperationException($"Could not locate base path (tried: {path})");

        // return as relative path for concision
        return Path.GetRelativePath(Environment.CurrentDirectory, path);
    }

    private class FilePathComparer : IComparer<string?> {
        private const string Discovery = "Discovery.fs";

        public int Compare(string? x, string? y) {
            if (x == null || y == null) return 0;

            // always sort Discovery to bottom
            if (x == Discovery || y == Discovery)
                return x == Discovery ? 1 : -1;

            var defaultComparison = string.CompareOrdinal(x, y);

            // attempt to decompose the path into {Event}/{Solver}.{ext}
            var xParts = x.Split(['/', '.'], 3);
            var yParts = y.Split(['/', '.'], 3);
            if (xParts.Length < 2 || yParts.Length < 2)
                return defaultComparison;

            // handle events
            if (!int.TryParse(xParts[0], out var xEvent) || !int.TryParse(yParts[0], out var yEvent))
                return defaultComparison;

            if (xEvent > yEvent) return 1;
            if (xEvent < yEvent) return -1;

            // handle days
            var xMatch = Puzzle.DayPattern.Match(xParts[1]);
            var yMatch = Puzzle.DayPattern.Match(yParts[1]);
            if (!xMatch.Success || !yMatch.Success)
                return defaultComparison;

            var xDay = Puzzle.GetDay(xMatch);
            var yDay = Puzzle.GetDay(yMatch);
            if (xDay > yDay) return 1;
            if (xDay < yDay) return -1;

            // handle suffices
            var xSuffix = Puzzle.GetSuffix(xMatch);
            var ySuffix = Puzzle.GetSuffix(yMatch);
            return string.CompareOrdinal(xSuffix, ySuffix);
        }
    }
}