reportextension 50100 MyReportExtension extends MyReport
{
    dataset
    {
        modify(MyDataItem)
        {
            trigger OnBeforePreDataItem()
            var
                MyValue: Text;
            begin
                MyDataItem.SetFilter(MyField, [|'*%1*'|], MyValue);
                MyDataItem.SetFilter(MyField, [|'@%1'|], MyValue);
                MyDataItem.SetFilter(MyField, [|'?%1'|], MyValue);
            end;
        }
        addlast(MyDataItem)
        {
            dataitem(MyAddedDataItem; MyTable)
            {
                trigger OnPreDataItem()
                var
                    MyValue: Text;
                begin
                    SetFilter(MyField, [|'*%1*'|], MyValue);
                    SetFilter(MyField, [|'@%1'|], MyValue);
                    SetFilter(MyField, [|'?%1'|], MyValue);
                    MyAddedDataItem.SetFilter(MyField, [|'*%1*'|], MyValue);
                    MyAddedDataItem.SetFilter(MyField, [|'@%1'|], MyValue);
                    MyAddedDataItem.SetFilter(MyField, [|'?%1'|], MyValue);
                end;
            }
        }
    }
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