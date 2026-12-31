enum 50100 Status
{
    value(0; Open) { }
    value(1; Closed) { }
}

codeunit 50100 MyCodeunit
{
    procedure MyProcedure([|Status: Enum Status|]): Integer
    begin
        exit(Status.Names().Count());
    end;
}
