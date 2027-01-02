codeunit 50000 MyCodeunit
{
    Permissions = tabledata TableA = r, tabledata TableB = r, tabledata TableC = r;

    procedure DoSomething()
    var
        TableA: Record TableA;
        TableB: Record TableB;
    begin
        TableA.FindFirst();
        TableB.FindFirst();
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