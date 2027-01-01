table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer)
        {
            trigger OnValidate()
            begin
                [|Get(1)|];
            end;
        }
        field(2; MyField2; Code[20]) { }
    }

    keys
    {
        key(PK; MyField, MyField2) { }
    }
}
