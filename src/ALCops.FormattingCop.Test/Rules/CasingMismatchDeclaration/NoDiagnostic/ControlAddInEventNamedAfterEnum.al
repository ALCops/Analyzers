enum 50100 ScanFailure
{
    value(0; None) { }
}

controladdin MyControlAddIn
{
    // The event name is a declaration: only the enum reference is a casing mismatch.
    event [|scanfailure|](Reason: Enum scanfailure);
}
