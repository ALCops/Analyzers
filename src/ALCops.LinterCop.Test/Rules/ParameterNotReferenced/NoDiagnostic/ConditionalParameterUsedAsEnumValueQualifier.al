enum 50100 Status
{
    value(0; Open) { }
    value(1; Closed) { }
}

codeunit 50100 MyCodeunit
{
    procedure MyProcedure(Flag: Boolean; [|Status: Enum Status|]): Enum Status
    begin
        exit(Flag ? Status::Open : Status::Closed);
    end;
}
