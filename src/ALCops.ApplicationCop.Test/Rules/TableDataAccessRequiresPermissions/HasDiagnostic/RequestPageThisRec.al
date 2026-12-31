report 50000 MyReport
{
    ProcessingOnly = true;

    requestpage
    {
        SourceTable = MyTable;

        trigger OnOpenPage()
        begin
            [|this.Rec.FindFirst();|]
            [|this.Rec.Insert();|]
            [|this.Rec.Modify();|]
            [|this.Rec.Delete();|]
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
