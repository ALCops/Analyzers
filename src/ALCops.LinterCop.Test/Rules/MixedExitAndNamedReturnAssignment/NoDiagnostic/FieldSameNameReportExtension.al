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
}

reportextension 50100 MyReportExt extends MyReport
{
    dataset
    {
        addlast(MyDataItem)
        {
            dataitem(AddedDataItem; MyTable) { }
        }
    }

    procedure ComputeTargetDataItem() Result: Integer
    begin
        MyDataItem.Result := 5;
        [|exit(1);|]
    end;

    procedure ComputeAddedDataItem() Result: Integer
    begin
        AddedDataItem.Result := 5;
        [|exit(1);|]
    end;
}
