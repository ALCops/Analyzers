table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
        field(2; Result; Integer) { }
    }
}

xmlport 50100 MyXmlport
{
    schema
    {
        textelement(Root)
        {
            tableelement(MyElement; MyTable)
            {
                fieldelement(MyField; MyElement.MyField) { }
            }
        }
    }

    procedure Compute() Result: Integer
    begin
        MyElement.Result := 5;
        [|exit(1);|]
    end;
}
