codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
        i: Integer;
    begin
        i := [|MyTable.Count() + 0|];
        i := [|MyTable.Count() - 0|];
        i := [|0 - MyTable.Count()|];
        i := [|MyTable.Count() * 0|];
        i := [|(MyTable.Count()) + 0|];
        i := [|0 - (MyTable.Count())|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
    }
}
