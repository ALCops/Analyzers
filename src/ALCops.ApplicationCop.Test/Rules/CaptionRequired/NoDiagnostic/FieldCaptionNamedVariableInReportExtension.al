reportextension 50101 MyReportExtension extends MyReport
{
    requestpage
    {
        layout
        {
            addlast(Content)
            {
                field([|MyControl|]; OtherTable.OtherField) { }
            }
        }
    }

    var
        OtherTable: Record OtherTable;
}

report 50100 MyReport
{
    Caption = 'My Report';
    ProcessingOnly = true;

    requestpage
    {
        layout
        {
            area(Content)
            {
            }
        }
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
