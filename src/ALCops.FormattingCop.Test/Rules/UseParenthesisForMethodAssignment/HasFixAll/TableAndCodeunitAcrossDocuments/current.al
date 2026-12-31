codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
    begin
        [|MyTable.ReadIsolation := IsolationLevel::ReadCommitted;|]
        [|MyTable.SetValue := 5;|]
    end;
}
/*EOD*/
table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        [|Rec.ReadIsolation := IsolationLevel::ReadCommitted;|]
        [|SetValue := 5;|]
        if MyField = 0 then
            [|Rec.SetValue := MyField + 1|]
        else
            [|SetValue := 7;|] // note
    end;

    procedure SetValue(NewValue: Integer)
    begin
    end;
}