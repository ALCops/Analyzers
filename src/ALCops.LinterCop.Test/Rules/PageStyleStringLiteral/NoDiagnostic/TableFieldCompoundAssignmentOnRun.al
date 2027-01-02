codeunit 50100 MyCodeunit
{
    TableNo = MyTable;

    trigger OnRun()
    begin
        Rec.MyField += [|'Standard'|];
        MyField += [|'Standard'|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}
