codeunit 50100 MyCodeunit
{
    procedure ForLoop() Result: Integer
    begin
        for Result := 1 to 3 do;
        [|exit(2);|]
    end;

    procedure ForEachLoop(Values: List of [Integer]) Result: Integer
    begin
        foreach Result in Values do;
        [|exit(2);|]
    end;
}
