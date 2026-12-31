pageextension 50101 MyPageExtension extends MyPage
{
    layout
    {
        addlast(Content)
        {
            field([|MyControl|]; Rec.MyField) { }
        }
    }
}

page 50100 MyPage
{
    Caption = 'My Page';
    SourceTable = MyTable;

    layout
    {
        area(Content)
        {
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
