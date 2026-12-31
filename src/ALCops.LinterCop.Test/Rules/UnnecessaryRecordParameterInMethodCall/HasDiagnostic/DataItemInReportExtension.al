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
        }
    }
}

reportextension 50100 MyReportExt extends MyReport
{
    dataset
    {
        modify(MyDataItem)
        {
            trigger OnAfterAfterGetRecord()
            begin
                MyDataItem.MyProcedure([|MyDataItem|]);
            end;
        }
        addlast(MyDataItem)
        {
            dataitem(AddedDataItem; MyTable)
            {
                trigger OnAfterGetRecord()
                begin
                    AddedDataItem.MyProcedure([|AddedDataItem|]);
                    MyProcedure([|AddedDataItem|]);
                end;
            }
        }
    }
}
