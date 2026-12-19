codeunit 50100 MyCodeunit
{
    local procedure MyProcedure(
#if CLEAN25
        First: Integer; Second: Integer
#endif
    )[|;|]
    begin
    end;
}
