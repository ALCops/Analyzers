table 50000 MyTable
{
    Permissions = [|tabledata MyTable = rim|];

    fields
    {
        field(1; MyField; Integer)
        {
            trigger OnValidate()
            begin
                FindFirst();
                Insert();
                Modify();
            end;
        }
    }
}
