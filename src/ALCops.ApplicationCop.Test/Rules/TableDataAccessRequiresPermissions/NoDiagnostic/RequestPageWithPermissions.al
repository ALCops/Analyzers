report 50000 MyReport
{
    ProcessingOnly = true;
    Permissions = tabledata MyTable = rimd;

    requestpage
    {
        SourceTable = MyTable;

        trigger OnOpenPage()
        begin
            [|Rec.FindFirst();|]
            [|Rec.Insert();|]
            [|Rec.Modify();|]
            [|Rec.Delete();|]
            [|FindFirst();|]
            [|Insert();|]
            [|Modify();|]
            [|Delete();|]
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
