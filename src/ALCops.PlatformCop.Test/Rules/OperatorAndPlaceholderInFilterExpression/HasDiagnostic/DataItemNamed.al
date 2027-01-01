report 50100 MyReport
{
    dataset
    {
        dataitem(MyDataItem; MyTable)
        {
            trigger OnPreDataItem()
            var
                MyValue: Text;
            begin
                MyDataItem.SetFilter(MyField, [|'*%1*'|], MyValue);
                MyDataItem.SetFilter(MyField, [|'@%1'|], MyValue);
                MyDataItem.SetFilter(MyField, [|'?%1'|], MyValue);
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
}