xmlport 50100 MyXmlPort
{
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
        [|Get|]();
        [|FindFirst|];
    end;

    procedure MyProcedure()
    begin
        [|Get|]();
        [|FindFirst|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}
