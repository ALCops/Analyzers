report 50100 MyReport
{
    requestpage
    {
        SourceTable = MyTable;
        SourceTableTemporary = true;

        trigger OnOpenPage()
        begin
            [|this.Rec.Validate(MyField, 1)|];
            [|this.Rec.Insert(true)|];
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
