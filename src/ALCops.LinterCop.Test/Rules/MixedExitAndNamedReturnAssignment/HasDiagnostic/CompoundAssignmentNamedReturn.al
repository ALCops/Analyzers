codeunit 50100 MyCodeunit
{
    procedure Add() Result: Integer
    begin
        Result += 1;
        [|exit(2);|]
    end;

    procedure Subtract() Result: Integer
    begin
        Result -= 1;
        [|exit(2);|]
    end;

    procedure Multiply() Result: Integer
    begin
        Result *= 2;
        [|exit(2);|]
    end;

    procedure Divide() Result: Decimal
    begin
        Result /= 2;
        [|exit(2);|]
    end;

    procedure Append() Result: Text
    begin
        Result += 'a';
        [|exit('b');|]
    end;
}
