page 50000 MyPage
{
    SourceTable = MyTable;

    trigger OnOpenPage()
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

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
