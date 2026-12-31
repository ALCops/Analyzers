namespace MyPublisher.MyExtension.MyAppDomain;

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
        MyValue := Enum::MyPublisher.MyExtension.MyAppDomain.Status::Open;
    end;
}
