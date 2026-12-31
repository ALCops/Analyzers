codeunit 50101 Helper
{
    procedure Name(Value: Text)
    begin
        Message(Value);
    end;
}

codeunit 50100 MyCodeunit
{
    procedure MyProcedure(var [|Helper: Codeunit Helper|])
    begin
        Helper.Name := 'x';
    end;
}
