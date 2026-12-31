report 50000 MyReport
{
    ProcessingOnly = true;
    Permissions = tabledata MyTable = r;
    requestpage
    {
        SourceTable = MyTable;

        trigger OnOpenPage()
        begin
            Rec.FindFirst();
        end;
    }
}
/*EOD*/
table 50001 MyOtherTable
{
    Caption = 'My Other Table';
    Permissions = tabledata MyOtherTable = r;
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure DoSomething()
    begin
        FindFirst();
    end;
}
/*EOD*/
table 50000 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}