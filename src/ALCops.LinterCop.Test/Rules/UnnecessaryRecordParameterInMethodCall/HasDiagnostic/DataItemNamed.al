table 50100 MyTable
{
    fields
    {
        field(1; Name; Text[100]) { }
    }

    procedure MyProcedure(MyTableParam: Record MyTable)
    begin
    end;
}

report 50100 MyReport
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(MyDataItem; MyTable)
        {
            trigger OnAfterGetRecord()
            begin
                MyDataItem.MyProcedure([|MyDataItem|]);
            end;
        }
    }
}
