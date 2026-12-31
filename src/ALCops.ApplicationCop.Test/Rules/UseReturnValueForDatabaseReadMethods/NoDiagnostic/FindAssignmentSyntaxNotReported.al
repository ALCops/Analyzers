codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
    begin
        // Pins a known false negative: the result is discarded, but assignment syntax is not reported yet.
        [|MyTable.Find := '-'|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }

    procedure MyProcedure()
    begin
        // Pins a known false negative: the result is discarded, but assignment syntax is not reported yet.
        [|Find := '-'|];
    end;
}
