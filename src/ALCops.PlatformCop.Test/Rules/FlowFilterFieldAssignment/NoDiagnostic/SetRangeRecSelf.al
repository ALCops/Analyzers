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

    procedure MyProcedure()
    begin
        Rec.SetRange([|"My Filter"|], '1');
    end;
}
