report 50100 MyReport
{
    Caption = 'My Report';
    ProcessingOnly = true;

    requestpage
    {
        SourceTable = MyTable;

        layout
        {
            area(Content)
            {
                field([|MyControl|]; OtherTable.OtherField) { }
            }
        }
    }

    var
        OtherTable: Record OtherTable;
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
