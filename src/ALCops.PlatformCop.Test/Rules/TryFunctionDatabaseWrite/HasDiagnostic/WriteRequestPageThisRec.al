report 50100 MyReport
{
    ProcessingOnly = true;

    requestpage
    {
        SourceTable = MyTable;

        [TryFunction]
        procedure TryWork()
        begin
            [|this.Rec.Insert()|];
            [|this.Rec.Modify|];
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
