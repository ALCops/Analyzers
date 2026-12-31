report 50100 MyReport
{
    dataset
    {
        dataitem(MyDataItem; MyTable)
        {
            trigger OnAfterGetRecord()
            begin
                MyDataItem.MyExtField := [|'Standard'|];
                MyExtField := [|'Standard'|];
            end;
        }
    }
}

tableextension 50100 MyTableExt extends MyTable
{
    fields
    {
        field(50100; MyExtField; Text[50]) { }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}
