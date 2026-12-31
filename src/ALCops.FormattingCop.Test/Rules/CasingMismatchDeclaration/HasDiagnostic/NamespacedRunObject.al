namespace MyNs;

page 50000 MyActionPage
{
    actions
    {
        area(Processing)
        {
            action(RunPage)
            {
                RunObject = page [|myns|].MyPage;
            }
            action(RunCodeunit)
            {
                RunObject = codeunit [|myns|].MyCodeunit;
            }
            action(RunReport)
            {
                RunObject = report [|myns|].MyReport;
            }
            action(RunQuery)
            {
                RunObject = query [|myns|].MyQuery;
            }
            action(RunXmlPort)
            {
                RunObject = xmlport [|myns|].MyXmlPort;
            }
        }
    }
}

page 50001 MyPage
{
}

codeunit 50000 MyCodeunit
{
}

report 50000 MyReport
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(MyDataItem; MyTable) { }
    }
}

query 50000 MyQuery
{
    elements
    {
        dataitem(MyItem; MyTable)
        {
            column(MyField; MyField) { }
        }
    }
}

xmlport 50000 MyXmlPort
{
    schema
    {
        textelement(Root)
        {
            tableelement(MyElement; MyTable)
            {
                textelement(Child) { }
            }
        }
    }
}

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}
