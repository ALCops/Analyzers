tableextension 50101 MyTableExtension extends MyTable
{
    fields
    {
        field(50100; "My Extension Filter"; Code[10])
        {
            FieldClass = FlowFilter;
        }
    }

    procedure MyProcedure()
    begin
        Rec.[|"My Filter"|] := '1';
        Rec.[|"My Extension Filter"|] := '1';
    end;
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
