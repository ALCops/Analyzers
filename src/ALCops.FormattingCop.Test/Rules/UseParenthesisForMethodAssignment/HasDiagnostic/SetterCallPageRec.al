page 50100 MyPage
{
    SourceTable = MyTable;

    trigger OnOpenPage()
    begin
        [|Rec.ReadIsolation := IsolationLevel::ReadCommitted;|]
        [|Rec.SetValue := 5;|]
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
