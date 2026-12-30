namespace MyPublisher.MyExtension;

codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    begin
        Codeunit.Run(Codeunit::MyPublisher.MyExtension.MyCodeunit);
    end;
}