codeunit 50100 MyPendingCodeunit
{
    ObsoleteState = Pending;
    ObsoleteReason = 'Not used anymore.';

    internal procedure [|MyProcedure|]()
    begin
    end;
}

table 50100 MyPendingTable
{
    ObsoleteState = Pending;
    ObsoleteReason = 'Not used anymore.';

    fields
    {
        field(1; MyField; Integer) { }
    }

    internal procedure [|MyProcedure|]()
    begin
    end;
}

table 50101 MyRemovedTable
{
    ObsoleteState = Removed;
    ObsoleteReason = 'Not used anymore.';

    fields
    {
        field(1; MyField; Integer) { }
    }

    internal procedure [|MyProcedure|]()
    begin
    end;
}
