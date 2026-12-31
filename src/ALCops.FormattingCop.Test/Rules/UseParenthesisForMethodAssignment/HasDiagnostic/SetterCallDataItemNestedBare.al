report 50100 MyReport
{
    dataset
    {
        dataitem(OuterItem; MyTable)
        {
            dataitem(InnerItem; MyTable)
            {
                trigger OnAfterGetRecord()
                begin
                    [|ReadIsolation := IsolationLevel::ReadCommitted;|]
                    [|SetValue := 5;|]
                end;
            }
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
