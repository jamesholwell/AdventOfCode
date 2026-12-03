using AdventOfCode.Services;

namespace AdventOfCode.Functions;

internal class NextSolver {
    public void Execute() {
        if (!Workflow.TryLocateSolver(out var sourcePath, out int? @event, out int? day, out string? suffix)) {
            Console.WriteError("No solver detected");
            return;
        }

        if (!Workflow.TryStageFile(sourcePath!, @event, true, out var targetPath))
            throw new InvalidOperationException("Failed to stage file during finish");
        
        // try to rebuild the library
        if (!Workflow.Build()) {
            Console.WriteError($"Build failed after committing {sourcePath} to library");
            return;
        }
        
        // delete the source
        File.Delete(sourcePath!);

        // try to extract the day
        if (@event.HasValue && day < 25) {
            var nextPuzzle = new PuzzleArguments { Event = @event.Value, Day = day.Value + 1, Suffix = suffix };
            if (Workflow.TryInitialiseSolver(nextPuzzle, false, out _)) {
                Console.WriteMessage($"Archived solver {sourcePath} and initialized Day {day + 1}");
                return;
            }
        }

        // otherwise delete the source directory if empty
        var sourceDirectory = Path.GetDirectoryName(sourcePath!)!;
        if (Directory.GetFiles(sourceDirectory).Length == 0)
            Directory.Delete(sourceDirectory);
        
        Console.WriteMessage($"Archived solver {sourcePath} to {targetPath}");
    }
}