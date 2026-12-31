codeunit 50100 MyCodeunit
{
    procedure ComputeNumbers() Result: array[2] of Integer
    begin
        Result[1] := 5;
        [|exit;|]
    end;

    procedure ComputeTexts() Result: array[2] of Text
    begin
        Result[1][1] := 'A';
        [|exit;|]
    end;
}
