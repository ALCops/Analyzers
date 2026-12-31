enum 50100 Status
{
    value(0; Open) { }
    value(1; Closed) { }
}

codeunit 50100 MyCodeunit
{
    procedure MyProcedure(Flag: Boolean; [|Status: Integer|])
    var
        MyValue: Enum Status;
    begin
        MyValue := Flag ? Enum::Status::Open : Enum::Status::Closed;
    end;
}
