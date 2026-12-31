table 50000 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure DoSomething()
    begin
        [|FindFirst();|]
        [|Insert();|]
        [|Modify();|]
        [|Delete();|]
    end;
}
