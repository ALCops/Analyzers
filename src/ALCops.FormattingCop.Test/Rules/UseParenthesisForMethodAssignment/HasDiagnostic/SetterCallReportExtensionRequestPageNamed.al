reportextension 50100 MyReportExtension extends MyReport
{
    requestpage
    {
        trigger OnOpenPage()
        var
            MyTable: Record MyTable;
        begin
            [|MyTable.ReadIsolation := IsolationLevel::ReadCommitted;|]
            [|MyTable.SetValue := 5;|]
            [|MyItem.ReadIsolation := IsolationLevel::ReadCommitted;|]
            [|MyItem.SetValue := 5;|]
        end;
    }
}

report 50100 MyReport
{
    dataset
    {
        dataitem(MyItem; MyTable) { }
    }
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
