codeunit 50101 Helper
{
    procedure Name(Value: Text)
    begin
        Message(Value);
    end;
}

codeunit 50100 MyCodeunit
{
    procedure MyProcedure([|NewName: Text|])
    var
        Helper: Codeunit Helper;
    begin
        Helper.Name := NewName;
    end;
}
