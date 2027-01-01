codeunit 50100 MyCodeunit
{
    procedure [|BuildNumbers|](Input: Integer) Results: array[2] of Integer
    begin
        if Input = 1 then
            Results[1] := 5;
    end;

    procedure [|BuildText|](Input: Integer) Result: Text
    begin
        if Input = 1 then
            Result[1] := 'A';
    end;
}
