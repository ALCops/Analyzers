codeunit 50100 MyCodeunit
{
    procedure Compute() Result: Integer
    begin
        this.Result := 5;
        [|exit(1);|]
    end;

    procedure Result(Value: Integer)
    begin
    end;
}
