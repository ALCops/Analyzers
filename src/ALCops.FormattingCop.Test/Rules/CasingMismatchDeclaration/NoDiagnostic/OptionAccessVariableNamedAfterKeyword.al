codeunit 50100 MyCodeunit
{
    procedure MyProcedure(action: Option Create,Delete)
    begin
        // The dictionary knows `Action` as a symbol kind, but the parameter is what the name refers to.
        action := [|action|]::[|Create|];
        action := [|action|]::Delete;
    end;
}