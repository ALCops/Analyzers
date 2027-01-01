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
    procedure [|BuildWithField|]() Result: Record MyTable
    begin
        with Result do
            "No." := 'A';
    end;

    procedure [|BuildWithBuiltInMethod|](No: Code[20]) Result: Record MyTable
    begin
        with Result do begin
            Get(No);
        end;
    end;

    procedure [|BuildInsideOtherRecord|](var Other: Record MyTable) Result: Integer
    begin
        with Other do
            Result := Counter;
    end;

    procedure [|BuildInValue|](No: Code[20]) Result: Record MyTable
    begin
        with GetOther(Result.Get(No)) do
            Counter := 1;
    end;

    local procedure GetOther(Found: Boolean) Other: Record MyTable
    begin
        if Found then;
        Other.Init();
    end;
}
