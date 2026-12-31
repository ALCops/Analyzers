codeunit 50100 MyCodeunit
{
    procedure Compute() Result: Text
    begin
        Result[1] := 'A';
        [|exit('B');|]
    end;

    procedure ComputeCode() Result: Code[20]
    begin
        Result[1] := 'A';
        [|exit('B');|]
    end;

    procedure ComputeCompound() Result: Text
    begin
        Result[1] += 1;
        [|exit('B');|]
    end;
}
