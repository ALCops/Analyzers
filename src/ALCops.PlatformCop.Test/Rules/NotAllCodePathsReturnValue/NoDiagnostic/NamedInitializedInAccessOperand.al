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
    procedure [|BuildInFieldInstance|](A: Boolean; B: Boolean) Result: Record MyTable
    var
        Value: Code[20];
    begin
        Value := Copy(Result, A or B)."No.";
    end;

    procedure [|BuildInArrayIndex|](No: Code[20]; A: Boolean; B: Boolean) Result: Record MyTable
    var
        Numbers: array[2] of Integer;
    begin
        Numbers[Pick(Result.Get(No), A and B)] := 1;
    end;

    procedure [|BuildInTextIndex|](No: Code[20]; Txt: Text; A: Boolean; B: Boolean) Result: Record MyTable
    var
        Letter: Char;
    begin
        Letter := Txt[Pick(Result.Get(No), A and B)];
    end;

    local procedure Copy(var MyTable: Record MyTable; Strict: Boolean) NewTable: Record MyTable
    begin
        if Strict then
            MyTable."No." := 'A';
        NewTable := MyTable;
    end;

    local procedure Pick(Found: Boolean; Strict: Boolean): Integer
    begin
        if Found and Strict then
            exit(1);
        exit(2);
    end;
}
