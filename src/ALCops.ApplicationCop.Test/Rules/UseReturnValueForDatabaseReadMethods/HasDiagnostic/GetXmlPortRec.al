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
        Rec.[|Get|]();
        Rec.[|FindFirst|];
    end;

    procedure MyProcedure()
    begin
        Rec.[|Get|]();
        Rec.[|FindFirst|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}
