table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
        field(2; Result; Integer) { }
    }
}

report 50100 MyReport
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(MyDataItem; MyTable) { }
    }

    procedure Compute() Result: Integer
    begin
        MyDataItem.Result := 5;
        [|exit(1);|]
    end;
}
