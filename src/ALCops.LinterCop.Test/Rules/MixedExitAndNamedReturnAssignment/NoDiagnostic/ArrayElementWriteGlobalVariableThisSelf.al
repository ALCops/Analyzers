codeunit 50100 MyCodeunit
{
    var
        Result: array[2] of Integer;

    procedure Compute() Result: Integer
    begin
        this.Result[1] := 5;
        [|exit(1);|]
    end;
}
