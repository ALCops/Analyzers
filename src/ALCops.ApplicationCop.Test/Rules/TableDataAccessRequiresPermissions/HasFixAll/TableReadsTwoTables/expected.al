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

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}