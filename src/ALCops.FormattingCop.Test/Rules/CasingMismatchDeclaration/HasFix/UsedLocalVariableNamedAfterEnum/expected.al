enum 50100 ScanFailure
{
    value(0; None) { }
}

codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        scanfailure: Enum ScanFailure;
    begin
        Message(Format(scanfailure));
    end;
}