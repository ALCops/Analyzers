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
                field([|MyControl|]; this.Rec.MyField) { }
            }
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
