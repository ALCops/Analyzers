xmlport 50000 MyXmlPort
{
    Direction = Export;

    schema
    {
        textelement(Root) { }
    }

    requestpage
    {
        SourceTable = MyTable;
    }

    trigger OnPreXmlPort()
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

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
