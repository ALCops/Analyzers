report 50100 MyReport
{
    requestpage
    {
        SourceTable = MyTable;

        trigger OnOpenPage()
        begin
            this.Rec.[|"My Filter"|] := '1';
        end;
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
        field(2; "My Filter"; Code[10])
        {
            FieldClass = FlowFilter;
        }
    }
}
