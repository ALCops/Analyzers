report 50000 MyReport
{
    ProcessingOnly = true;
    Permissions = tabledata MyTable = d;
    requestpage
    {
        SourceTable = MyTable;

        trigger OnOpenPage()
        begin
            [|Rec.FindFirst();|]
            [|Rec.Modify();|]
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