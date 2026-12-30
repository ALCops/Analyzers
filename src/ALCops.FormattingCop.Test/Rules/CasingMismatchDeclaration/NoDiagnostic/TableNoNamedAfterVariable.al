table 50100 ScanFailure
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}

codeunit 50100 MyCodeunit
{
    TableNo = scanfailure;

    var
        [|scanfailure|]: Record ScanFailure;
}
