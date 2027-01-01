codeunit 50100 MyCodeunit
{
    TableNo = MyTable;

    trigger OnRun()
    var
        MyValue: Text;
    begin
        Rec.SetFilter(MyField, [|'*%1*'|], MyValue);
        Rec.SetFilter(MyField, [|'@%1'|], MyValue);
        Rec.SetFilter(MyField, [|'?%1'|], MyValue);
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}