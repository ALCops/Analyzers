enum 50100 ScanFailure
{
    value(0; None) { }
}

codeunit 50100 scanfailure
{
    var
        Reason: Enum [|scanfailure|];
}
