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
                SetFilter(MyField, [|'*%1*'|], MyValue);
                SetFilter(MyField, [|'@%1'|], MyValue);
                SetFilter(MyField, [|'?%1'|], MyValue);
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