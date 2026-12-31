page 50100 MyPage
{
    Caption = 'My Page';

    layout
    {
        area(Content)
        {
            field([|MyControl|]; OtherTable.OtherField) { }
        }
    }

    var
        OtherTable: Record OtherTable;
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
