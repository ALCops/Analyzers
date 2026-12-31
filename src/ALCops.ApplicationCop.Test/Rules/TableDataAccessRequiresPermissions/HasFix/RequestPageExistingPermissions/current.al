report 50000 MyReport
{
    ProcessingOnly = true;
    Permissions = tabledata MyTable = i;

    requestpage
    {
        SourceTable = MyTable;

        trigger OnOpenPage()
        begin
            [|Rec.FindFirst();|]
        end;
    }
}

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
