table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
        field(2; Result; Integer) { }
    }
}

report 50100 MyObject
{
    ProcessingOnly = true;

    requestpage
    {
        SourceTable = MyTable;

        procedure Compute() Result: Integer
        begin
            this.Rec.Result := 5;
            [|exit(1);|]
        end;
    }
}
