report 50000 MyReport
{
    ProcessingOnly = true;
    Permissions = tabledata MyTable = rm;
    requestpage
    {
        SourceTable = MyTable;

        trigger OnOpenPage()
        begin
            Rec.FindFirst();
            Rec.Modify();
        end;
    }
}
/*EOD*/
table 50001 MyOtherTable
{
    Caption = 'My Other Table';
    Permissions = tabledata MyOtherTable = r, tabledata MyTable = r;
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure DoSomething()
    var
        MyTable: Record MyTable;
    begin
        FindFirst();
        MyTable.FindFirst();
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