namespace MyNs;

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}

xmlport 50000 MyXmlPort
{
    schema
    {
        textelement(Root)
        {
            tableelement(MyElement; [|myns|].MyTable)
            {
                textelement(Child) { }
            }
        }
    }
}
