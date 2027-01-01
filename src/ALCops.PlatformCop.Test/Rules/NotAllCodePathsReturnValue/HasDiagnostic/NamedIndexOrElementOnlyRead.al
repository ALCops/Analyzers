table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
        field(2; Counter; Integer) { }
    }
}

codeunit 50100 MyCodeunit
{
    procedure [|ReadTextIndex|]() Result: Text
    var
        Buffer: Text;
    begin
        Buffer := 'A';
        Buffer[1] := Result[1];
    end;

    procedure [|ReadArrayElementAsIndex|]() Results: array[2] of Integer
    var
        Numbers: array[2] of Integer;
    begin
        Numbers[Results[1]] := 5;
    end;

    procedure [|PassElementByValue|]() Results: array[2] of Integer
    begin
        DoSomething(Results[1]);
    end;

    procedure [|WriteOtherRecordField|]() Result: Record MyTable
    var
        Other: array[2] of Record MyTable;
    begin
        Other[1]."No."[1] := 'A';
    end;

    local procedure DoSomething(Number: Integer)
    begin
    end;
}
