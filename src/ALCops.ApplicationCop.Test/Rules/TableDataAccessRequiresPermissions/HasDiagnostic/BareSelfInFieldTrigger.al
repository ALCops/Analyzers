table 50000 MyTable
{
    fields
    {
        field(1; MyField; Integer)
        {
            trigger OnValidate()
            begin
                [|FindFirst();|]
                [|Insert();|]
                [|Modify();|]
                [|Delete();|]
            end;
        }
    }
}
