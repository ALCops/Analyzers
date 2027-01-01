codeunit 50100 MyCodeunit
{
    [TryFunction]
    procedure TryWork()
    begin
        [|this.SetValue := 1|];
    end;

    procedure SetValue(NewValue: Integer)
    begin
    end;
}
