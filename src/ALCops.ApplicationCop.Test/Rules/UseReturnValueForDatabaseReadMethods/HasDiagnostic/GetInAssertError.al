codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
    begin
        // Pins a known false positive: the read is meant to raise the error, but it is still reported.
        asserterror MyTable.[|Get|]('MISSING');
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}
