namespace MyPublisher.MyExtension.MyAppDomain;

page 50100 MyPage
{
    Caption = 'My Page';
    SourceTable = MyPublisher.MyExtension.MyAppDomain.MyTable;

    layout
    {
        area(Content)
        {
            field([|MyControl|]; Rec.MyField) { }
        }
    }
}

table 50100 MyTable
{
    Caption = 'MyTable';

    fields
    {
        field(1; MyField; Code[20])
        {
            Caption = 'MyTable Field';
        }
    }
}
