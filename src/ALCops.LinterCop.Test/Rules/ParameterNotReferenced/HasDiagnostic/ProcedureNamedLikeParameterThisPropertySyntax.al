codeunit 50100 MyCodeunit
{
    procedure MyProcedure([|Name: Text|])
    begin
        this.Name := 'x';
    end;

    procedure Name(Value: Text)
    begin
        Message(Value);
    end;
}
