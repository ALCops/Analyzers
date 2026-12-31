codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    begin
        [|this.SetValue := 5;|]
    end;

    procedure SetValue(NewValue: Integer)
    begin
    end;
}
