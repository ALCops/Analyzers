codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        myKeyValue: Text;
        mySecret: Text;
    begin
        IsolatedStorage.Get([|myKeyValue|]);
        IsolatedStorage.Get(myKeyValue, [|1|]);
        IsolatedStorage.Get(myKeyValue, [|mySecret|], DataScope::Module);
        IsolatedStorage.Get(myKeyValue, 1, [|mySecret|]);
    end;
}