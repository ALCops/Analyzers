codeunit 50100 MyCodeunit
{
    var
        Result: Integer;

    procedure Compute() Result: Integer
    begin
        this.Result := 5;
        [|exit(1);|]
    end;
}
