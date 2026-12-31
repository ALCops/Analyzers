table 50000 MyTable
{
    InherentPermissions = rimd;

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
        [|FindFirst;|]
        [|Insert;|]
        [|Modify;|]
        [|Delete;|]
    end;
}
