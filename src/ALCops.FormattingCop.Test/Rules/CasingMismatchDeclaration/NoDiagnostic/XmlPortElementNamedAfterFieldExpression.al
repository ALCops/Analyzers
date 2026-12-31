table 50100 MyTable
{
    fields
    {
        field(1; name; Text[50]) { }
    }
}

xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(Root)
        {
            tableelement(MyElement; MyTable)
            {
                fieldelement([|Name|]; MyElement.Name) { }
            }
        }
    }
}
