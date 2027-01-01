reportextension 50101 MyReportExt extends MyReport
{
    dataset
    {
        modify(MyDataItem)
        {
            trigger OnAfterAfterGetRecord()
            var
                MyLabelLbl: Label 'My Label';
            begin
                MyDataItem.Get([|'ABCDEFGHIJK'|]); // 11 characters, exceeds Code[10]
                MyDataItem.Validate(MyField, [|MyDataItem.MyLongField|]);
                MyDataItem.SetFilter(MyField, '<>%1', [|MyDataItem.MyLongField|]);
                MyDataItem.MyField := [|MyLabelLbl|];
            end;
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
        field(1; "No."; Code[10]) { }
        field(2; MyField; Code[10]) { }
        field(3; MyLongField; Code[20]) { }
    }
}
