enum 50100 ScanFailure
{
    value(0; None) { }
}

controladdin MyControlAddIn
{
    event scanfailure(Reason: Enum [|scanfailure|]);
}
