table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
        field(2; "My Filter"; Integer)
        {
            FieldClass = FlowFilter;
        }
    }

    procedure MyProcedure()
    begin
        for Rec.[|"My Filter"|] := 1 to 10 do;
    end;
}
