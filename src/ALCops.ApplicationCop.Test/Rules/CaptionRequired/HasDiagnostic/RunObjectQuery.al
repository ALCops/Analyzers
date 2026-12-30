page 50100 MyPage
{
    Caption = 'My Page';

    actions
    {
        area(Processing)
        {
            action([|MyAction|])
            {
                RunObject = query MyQuery;
            }
        }
    }
}

query 50100 MyQuery
{
    Caption = 'My Query';

    elements
    {
        dataitem(MyDataItem; MyTable)
        {
            column(MyField; MyField) { }
        }
    }
}

table 50100 MyTable
{
    Caption = 'My Table';

    fields
    {
        field(1; MyField; Integer) { Caption = 'My Field'; }
    }
}
