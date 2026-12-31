reportextension 50100 MyReportExtension extends MyReport
{
    requestpage
    {
        trigger OnOpenPage()
        var
            MyTable: Record MyTable;
        begin
            [|MyTable.FindFirst|];
            if [|MyTable.IsEmpty|] then
                exit;
            [|MyTable.Modify|];
            [|MyItem.FindFirst|];
            if [|MyItem.IsEmpty|] then
                exit;
            [|MyItem.Modify|];
        end;
    }
}

report 50100 MyReport
{
    dataset
    {
        dataitem(MyItem; MyTable) { }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
