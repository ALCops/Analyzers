codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    begin
        [|SetValue := 5;|]
    end;

    procedure SetValue(NewValue: Integer)
    begin
    end;
}
