table 50100 MyTable
{
    fields
    {
        field(1; "No."; Integer) { }
        field(2; Name; Text[100]) { }
    }
}

xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(Root)
        {
            tableelement(MyElement; MyTable) { }
        }
    }

    procedure MyProcedure([|Name: Text|]): Text
    begin
        exit(MyElement.Name);
    end;
}
