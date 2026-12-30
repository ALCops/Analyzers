codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    begin
        Codeunit.Run(Codeunit::[|"MYCODEUNIT"|]);
    end;
}