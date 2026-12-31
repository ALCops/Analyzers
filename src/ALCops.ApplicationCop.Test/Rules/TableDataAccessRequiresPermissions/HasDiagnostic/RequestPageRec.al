report 50000 MyReport
{
    ProcessingOnly = true;

    requestpage
    {
        SourceTable = MyTable;

        trigger OnOpenPage()
        begin
            [|Rec.FindFirst();|]
            [|Rec.Insert();|]
            [|Rec.Modify();|]
            [|Rec.Delete();|]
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
