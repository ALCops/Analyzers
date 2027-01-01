codeunit 50100 MyCodeunit
{
    procedure [|BuildNumbers|]() Results: array[2] of Integer
    var
        i: Integer;
    begin
        i := 1;
        Results[i] := 5;
    end;

    procedure [|BuildMatrix|]() Results: array[2, 2] of Integer
    begin
        Results[1, 2] := 5;
    end;

    procedure [|BuildTexts|]() Results: array[2] of Text
    begin
        Results[1][1] := 'A';
    end;

    procedure [|BuildByVarArgument|](Txt: Text) Results: array[2] of Integer
    begin
        Evaluate(Results[1], Txt);
    end;
}
