report 50100 MyReport
{
    requestpage
    {
    }
}

reportextension 50100 MyReportExtension extends MyReport
{
    requestpage
    {
        trigger OnOpenPage()
        var
            TempMyTable: Record MyTable temporary;
        begin
            [|TempMyTable.Validate(MyField, 1)|];
            [|TempMyTable.Insert(true)|];
        end;
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
