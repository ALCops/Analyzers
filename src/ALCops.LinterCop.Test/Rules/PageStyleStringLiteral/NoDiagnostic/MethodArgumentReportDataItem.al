report 50100 MyReport
{
    dataset
    {
        dataitem(MyDataItem; MyTable)
        {
            trigger OnAfterGetRecord()
            begin
                MyDataItem.SetRange(MyField, [|'Standard'|]);
                MyDataItem.SetStyle([|'Standard'|]);
                SetRange(MyField, [|'Standard'|]);
                SetStyle([|'Standard'|]);
            end;
        }
    }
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
