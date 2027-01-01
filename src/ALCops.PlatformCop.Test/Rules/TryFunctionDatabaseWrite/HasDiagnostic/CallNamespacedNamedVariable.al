namespace MyPublisher.MyExtension.MyAppDomain;

codeunit 50100 MyCodeunit
{
    [TryFunction]
    procedure TryWork()
    var
        MyOtherCodeunit: Codeunit MyPublisher.MyExtension.MyAppDomain.MyOtherCodeunit;
    begin
        [|MyOtherCodeunit.MyProcedure()|];
    end;
}

codeunit 50101 MyOtherCodeunit
{
    procedure MyProcedure()
    begin
    end;
}
