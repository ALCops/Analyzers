codeunit 50100 MyCodeunit
{
    TableNo = MyTable;

    trigger OnRun()
    begin
        [|ReadIsolation := IsolationLevel::ReadCommitted;|]
        [|SetValue := 5;|]
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure SetValue(NewValue: Integer)
    begin
    end;
}
