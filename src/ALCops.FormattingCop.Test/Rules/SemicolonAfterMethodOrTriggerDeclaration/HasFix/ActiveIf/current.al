codeunit 50100 MyCodeunit
{
    local procedure MyProcedure()
#if not CLEAN25
    [|;|]// Keep this comment.
#endif
    begin
    end;
}
