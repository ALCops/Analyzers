reportextension 50100 MyReportExt extends MyReport
{
    dataset
    {
        modify(MyDataItem)
        {
            trigger OnAfterAfterGetRecord()
            begin
                MyDataItem.MyField := [|'Standard'|];
            end;
        }
        addlast(MyDataItem)
        {
            dataitem(MyAddedDataItem; MyTable)
            {
                trigger OnAfterGetRecord()
                begin
                    MyAddedDataItem.MyField := [|'Standard'|];
                    MyField := [|'Standard'|];
                end;
            }
        }
    }

    requestpage
    {
        trigger OnOpenPage()
        begin
            MyTable.MyField := [|'Standard'|];
        end;
    }

    var
        MyTable: Record MyTable;
}

report 50100 MyReport
{
    dataset
    {
        dataitem(MyDataItem; MyTable) { }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}
