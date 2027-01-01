xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(Root)
        {
            tableelement(MyElement; MyTable)
            {
                trigger OnPreXmlItem()
                var
                    MyValue: Text;
                begin
                    MyElement.SetFilter(MyField, [|'*%1*'|], MyValue);
                    MyElement.SetFilter(MyField, [|'@%1'|], MyValue);
                    MyElement.SetFilter(MyField, [|'?%1'|], MyValue);
                end;
            }
        }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}