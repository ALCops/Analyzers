codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
    begin
        if [|(MyTable.Count()) = 1|] then;
        if [|((MyTable.Count())) <> 1|] then;
        if [|1 < (MyTable.Count())|] then;
        if [|(MyTable.Count) > 1|] then;
        if [|(MyTable.Count()) < 2|] then;
        if [|2 > (MyTable.Count())|] then;
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
    }
}
