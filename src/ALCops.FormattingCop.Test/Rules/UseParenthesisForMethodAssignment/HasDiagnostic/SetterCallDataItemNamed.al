report 50100 MyReport
{
    dataset
    {
        dataitem(OuterItem; MyTable)
        {
            trigger OnAfterGetRecord()
            begin
                [|OuterItem.ReadIsolation := IsolationLevel::ReadCommitted;|]
                [|OuterItem.SetValue := 5;|]
            end;
        }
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
