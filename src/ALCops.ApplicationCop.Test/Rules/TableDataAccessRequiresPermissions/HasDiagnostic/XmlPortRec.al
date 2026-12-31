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
        [|Rec.FindFirst();|]
        [|Rec.Insert();|]
        [|Rec.Modify();|]
        [|Rec.Delete();|]
    end;

    procedure DoSomething()
    begin
        [|Rec.FindFirst();|]
        [|Rec.Insert();|]
        [|Rec.Modify();|]
        [|Rec.Delete();|]
    end;
}

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
