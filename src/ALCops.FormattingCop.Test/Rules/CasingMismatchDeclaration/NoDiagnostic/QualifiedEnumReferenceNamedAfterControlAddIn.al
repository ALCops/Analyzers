namespace MyCompany.Scanning;

enum 50100 ScanFailure
{
    value(0; None) { }
}

controladdin scanfailure
{
}

codeunit 50100 MyCodeunit
{
    var
        Reason: Enum MyCompany.Scanning.[|ScanFailure|];
}
