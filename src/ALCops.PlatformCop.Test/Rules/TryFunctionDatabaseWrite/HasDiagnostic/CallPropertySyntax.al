codeunit 50100 MyCodeunit
{
    [TryFunction]
    procedure TryWork()
    var
        MyOtherCodeunit: Codeunit MyOtherCodeunit;
    begin
        [|SetValue := 1|];
        [|MyOtherCodeunit.SetValue := 1|];
    end;

    procedure SetValue(NewValue: Integer)
    begin
    end;
}

codeunit 50101 MyOtherCodeunit
{
    procedure SetValue(NewValue: Integer)
    begin
    end;
}
