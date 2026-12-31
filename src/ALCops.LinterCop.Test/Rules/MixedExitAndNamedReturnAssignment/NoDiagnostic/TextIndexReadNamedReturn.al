codeunit 50100 MyCodeunit
{
    procedure Compute(Position: Integer) Result: Text
    var
        Letters: array[5] of Char;
        Buffer: Text;
    begin
        Letters[StrLen(Result) + 1] := 'A';
        Buffer[1] := Result[1];
        [|exit('B');|]
    end;
}
