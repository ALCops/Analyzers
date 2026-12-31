codeunit 50100 MyCodeunit
{
    procedure MyProcedure([|NewName: Text|])
    begin
        this.Name := NewName;
    end;

    procedure Name(Value: Text)
    begin
        Message(Value);
    end;
}
