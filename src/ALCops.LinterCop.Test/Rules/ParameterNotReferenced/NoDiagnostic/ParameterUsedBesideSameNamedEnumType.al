enum 50100 Status
{
    value(0; Open) { }
    value(1; Closed) { }
}

codeunit 50100 MyCodeunit
{
    procedure MyProcedure([|Status: Integer|])
    var
        MyValue: Enum Status;
    begin
        MyValue := Enum::Status::Open;
        if Status = 1 then
            MyValue := Enum::Status::Closed;
    end;
}
