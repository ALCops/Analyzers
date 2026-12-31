report 50000 MyReport
{
    ProcessingOnly = true;

    requestpage
    {
        trigger OnOpenPage()
        var
            MyRecord: Record MyTable;
        begin
            [|MyRecord.FindFirst();|]
            [|MyRecord.Insert();|]
            [|MyRecord.Modify();|]
            [|MyRecord.Delete();|]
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
