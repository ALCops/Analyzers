codeunit 50100 MyCodeunit
{
    procedure Caller()
    begin
        MyProcedure();
    end;

    [Obsolete('Not used anymore.', '1.0')]
    internal procedure [|MyProcedure|]()
    begin
    end;
}

codeunit 50101 MyObsoleteCodeunit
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

codeunit 50102 MyOtherCodeunit
{
    internal procedure MyProcedure()
    begin
    end;
}
