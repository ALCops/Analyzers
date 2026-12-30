enum 50100 ScanFailure
{
    value(0; None) { }
}

controladdin [|scanfailure|]
{
    event Failed(Reason: Enum scanfailure);
}
