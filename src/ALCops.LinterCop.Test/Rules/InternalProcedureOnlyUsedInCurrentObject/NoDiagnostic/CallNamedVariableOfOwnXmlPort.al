xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(MyRoot) { }
    }

    procedure Caller()
    var
        MyXmlPort: XmlPort MyXmlPort;
    begin
        MyXmlPort.MyProcedure();
    end;

    internal procedure [|MyProcedure|]()
    begin
    end;
}
