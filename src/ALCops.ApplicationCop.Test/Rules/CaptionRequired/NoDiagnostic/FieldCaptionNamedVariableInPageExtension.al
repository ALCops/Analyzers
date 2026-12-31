pageextension 50101 MyPageExtension extends MyPage
{
    layout
    {
        addlast(Content)
        {
            field([|MyControl|]; OtherTable.OtherField) { }
        }
    }

    var
        OtherTable: Record OtherTable;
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
        field(1; MyField; Code[20]) { }
    }
}

table 50101 OtherTable
{
    Caption = 'OtherTable';

    fields
    {
        field(1; OtherField; Code[20])
        {
            Caption = 'OtherTable Field';
        }
    }
}
