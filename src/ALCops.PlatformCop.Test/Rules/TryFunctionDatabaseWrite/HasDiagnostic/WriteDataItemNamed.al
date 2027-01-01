report 50100 MyReport
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(MyDataItem; MyTable) { }
    }

    [TryFunction]
    procedure TryWork()
    begin
        [|MyDataItem.Insert()|];
        [|MyDataItem.Modify|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
