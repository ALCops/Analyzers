codeunit 50100 MyCodeunit
{
    procedure MyProcedure(Prefix: Text)
    var
        MyTable: Record MyTable;
    begin
        MyTable.MyField += [|'Standard'|];
        MyTable.MyField += Prefix + [|'Standard'|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}
