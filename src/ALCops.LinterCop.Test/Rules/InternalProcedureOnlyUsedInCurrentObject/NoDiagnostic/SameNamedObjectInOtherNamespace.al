namespace MyPublisher.MyExtension.MyFirstDomain;

codeunit 50100 MyCodeunit
{
    internal procedure [|MyProcedure|]()
    begin
    end;
}
/*EOD*/
namespace MyPublisher.MyExtension.MySecondDomain;

codeunit 50101 MyCodeunit
{
    procedure Caller()
    var
        Other: Codeunit MyPublisher.MyExtension.MyFirstDomain.MyCodeunit;
    begin
        Other.MyProcedure();
    end;
}