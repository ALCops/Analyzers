pageextension 50100 MyPageExtension extends MyPage
{
    trigger OnOpenPage()
    begin
        [|Rec.ReadIsolation := IsolationLevel::ReadCommitted;|]
        [|Rec.SetValue := 5;|]
    end;
}

page 50100 MyPage
{
    SourceTable = MyTable;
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
