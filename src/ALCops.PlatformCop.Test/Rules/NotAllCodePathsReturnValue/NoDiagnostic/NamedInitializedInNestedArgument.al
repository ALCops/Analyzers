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
    procedure [|BuildInStatement|](No: Code[20]) Result: Record MyTable
    begin
        Message(Format(Result.Get(No)));
    end;

    procedure [|BuildInReceiver|](No: Code[20]) Result: Record MyTable
    begin
        GetList(Result.Get(No)).Add(1);
    end;

    procedure [|BuildInCondition|](No: Code[20]; A: Boolean; B: Boolean) Result: Record MyTable
    begin
        if Check(Result.Get(No), A or B) then;
    end;

    local procedure Check(Found: Boolean; Strict: Boolean): Boolean
    begin
        exit(Found and Strict);
    end;

    local procedure GetList(Found: Boolean) Numbers: List of [Integer]
    begin
        Numbers.Add(1);
    end;
}
