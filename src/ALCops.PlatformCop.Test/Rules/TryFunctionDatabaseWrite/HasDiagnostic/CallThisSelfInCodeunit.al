codeunit 50100 MyCodeunit
{
    [TryFunction]
    procedure TryWork()
    begin
        [|this.MyProcedure()|];
    end;

    procedure MyProcedure()
    begin
    end;
}
