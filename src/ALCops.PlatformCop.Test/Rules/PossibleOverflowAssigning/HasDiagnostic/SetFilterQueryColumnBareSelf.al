query 50100 MyQuery
{
    elements
    {
        dataitem(MyDataItem; MyTable)
        {
            column(MyColumn; MyField) { }
        }
    }

    trigger OnBeforeOpen()
    var
        MyLongCode: Code[20];
    begin
        SetFilter(MyColumn, '<>%1', [|MyLongCode|]);
        CurrQuery.SetFilter(MyColumn, '<>%1', [|MyLongCode|]);
    end;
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
