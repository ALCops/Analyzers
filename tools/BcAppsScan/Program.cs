using ALCops.BcAppsScan;

try
{
    return args switch
    {
        ["run", .. var rest] => await RunCommand.ExecuteAsync(rest).ConfigureAwait(false),
        ["diff", .. var rest] => DiffCommand.Execute(rest),
        _ => Usage(),
    };
}
catch (ArgumentException e)
{
    Console.Error.WriteLine(e.Message);
    return Usage();
}
catch (InvalidOperationException e)
{
    Console.Error.WriteLine(e.Message);
    return 1;
}

static int Usage()
{
    Console.Error.WriteLine("""
        BcAppsScan: run ALCops analyzers over an AL source folder (the pinned W1 Base Application of microsoft/BCApps) and compare two runs.

        run  --source <folder> --symbols <folder> --analyzers <dll>[;<dll>...] --ids <ID[,ID...]|all> --out <file> [--errors]
             Compiles every .al file under --source (an app.json there supplies the manifest and the dependencies,
             resolved from --symbols), runs the analyzers of the given assemblies that own a requested diagnostic
             ID, and writes one sorted line per reported diagnostic. An ID no analyzer owns is reported as a
             warning and yields no lines (the empty baseline of a new rule). --errors prints the first compiler
             errors. Exit code 3 when an analyzer threw; the AD lines are in the output file.

        diff --before <file> --after <file> [--sample <n>]
             Prints a markdown table with the before, after, new and removed counts per diagnostic ID, followed by
             up to n new and n removed lines per ID that changed. Identical lines are counted, not collapsed.
        """);
    return 2;
}
