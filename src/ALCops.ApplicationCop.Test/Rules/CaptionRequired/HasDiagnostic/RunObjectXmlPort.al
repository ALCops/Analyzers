page 50100 MyPage
{
    Caption = 'My Page';

    actions
    {
        area(Processing)
        {
            action([|MyAction|])
            {
                RunObject = xmlport MyXmlPort;
            }
        }
    }
}

xmlport 50100 MyXmlPort
{
    Caption = 'My XmlPort';

    schema
    {
        textelement(Root) { }
    }
}
