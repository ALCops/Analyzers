codeunit 50000 MyCodeunit
{
    Permissions = tabledata TableA = r, tabledata TableB = r, tabledata TableC = r;

    procedure DoSomething()
    var
        TableB: Record TableB;
        TableC: Record TableC;
    begin
        TableB.FindFirst();
        TableC.FindFirst();
    end;
}

table 50000 TableA
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}

table 50001 TableB
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}

table 50002 TableC
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}