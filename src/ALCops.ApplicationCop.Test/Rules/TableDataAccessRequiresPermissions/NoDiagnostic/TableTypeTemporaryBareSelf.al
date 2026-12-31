table 50000 MyTable
{
    TableType = Temporary;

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
