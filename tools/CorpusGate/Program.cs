using ALCops.CorpusGate;

return args switch
{
    ["run", .. var rest] => await RunCommand.ExecuteAsync(rest).ConfigureAwait(false),
    ["diff", .. var rest] => DiffCommand.Execute(rest),
    _ => Usage(),
};

static int Usage()
{
    Console.Error.WriteLine("""
        CorpusGate: run ALCops analyzers over an AL source corpus and compare two runs.

        run  --source <folder> --symbols <folder> --analyzers <dll>[;<dll>...] --ids <ID[,ID...]|all> --out <file> [--errors]
             Compiles every .al file under --source (an app.json there supplies the manifest and the dependencies,
             resolved from --symbols), runs the analyzers of the given assemblies that own a requested diagnostic
             ID, and writes one sorted line per reported diagnostic. --errors prints the first compiler errors.
             Exit code 3 when an analyzer threw; the AD0001 lines are in the output file.

        diff --before <file> --after <file> [--sample <n>]
             Prints a markdown table with the before, after, new and removed counts per diagnostic ID, followed by
             up to n new and n removed lines per ID that changed.
        """);
    return 2;
}
