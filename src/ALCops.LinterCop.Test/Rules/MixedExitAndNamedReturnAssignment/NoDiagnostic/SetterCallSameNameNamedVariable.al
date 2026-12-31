codeunit 50100 MyCodeunit
{
    procedure Compute() Result: Integer
    var
        MySetter: Codeunit MySetter;
    begin
        MySetter.Result := 5;
        [|exit(1);|]
    end;
}

codeunit 50101 MySetter
{
    procedure Result(Value: Integer)
    begin
    end;
}
