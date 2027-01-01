xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(Root) { }
    }

    trigger OnPreXmlPort()
    begin
        MyProcedure();
    end;

    internal procedure [|MyProcedure|]()
    begin
    end;
}
