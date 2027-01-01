table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer)
        {
            trigger OnValidate()
            begin
                [|MyField2|] := false;
                Validate([|MyField2|], false);
            end;
        }
        field(2; MyField2; Boolean)
        {
            FieldClass = FlowField;
        }
    }
}
