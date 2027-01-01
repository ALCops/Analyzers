codeunit 50100 MyPendingCodeunit
{
    ObsoleteState = Pending;
    ObsoleteReason = 'Not used anymore.';

    procedure Caller()
    begin
        MyProcedure();
    end;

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

    procedure Caller()
    begin
        MyProcedure();
    end;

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

    procedure Caller()
    begin
        MyProcedure();
    end;

    internal procedure [|MyProcedure|]()
    begin
    end;
}
