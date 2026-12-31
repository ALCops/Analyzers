codeunit 50100 MyCodeunit
{
    TableNo = MyTable;

    trigger OnRun()
    begin
        SetRange(MyField, [|'Standard'|]);
        SetStyle([|'Standard'|]);
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }

    procedure SetStyle(NewStyle: Text)
    begin
    end;
}
