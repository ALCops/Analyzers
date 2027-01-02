namespace MyPublisher.MyExtension.MyAppDomain;

codeunit 50100 MyCodeunit
{
    procedure Caller()
    var
        MySelf: Codeunit MyPublisher.MyExtension.MyAppDomain.MyCodeunit;
    begin
        MySelf.MyProcedure();
    end;

    internal procedure [|MyProcedure|]()
    begin
    end;
}
