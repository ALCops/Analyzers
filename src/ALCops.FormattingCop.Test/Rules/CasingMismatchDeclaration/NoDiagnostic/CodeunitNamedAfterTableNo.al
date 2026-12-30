table 50100 ScanFailure
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}

codeunit 50100 [|scanfailure|]
{
    TableNo = scanfailure;
}