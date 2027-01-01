table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer)
        {
            trigger OnValidate()
            begin
                [|Modify()|];
                [|Validate(MyField, 1)|];
            end;
        }
    }
}
