table 50100 MyTable
{
    fields
    {
        field(1; "No."; Integer) { }
        field(2; Name; Text[100]) { }
    }
}

report 50100 MyReport
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(MyDataItem; MyTable) { }
    }

    procedure MyProcedure([|Name: Text|])
    begin
        MyDataItem.SetRange(Name, 'x');
    end;
}
