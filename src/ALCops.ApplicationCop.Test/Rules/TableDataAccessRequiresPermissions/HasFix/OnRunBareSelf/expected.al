codeunit 50000 MyCodeunit
{
    TableNo = MyTable;
    Permissions = tabledata MyTable = m;
    trigger OnRun()
    begin
        Modify();
    end;
}

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
