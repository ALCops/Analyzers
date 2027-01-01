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
    procedure [|BuildWithReceiver|](No: Code[20]) Result: Record MyTable
    var
        Found: Boolean;
    begin
        Found := Result.Get(No);
    end;

    procedure [|BuildWithVarArgument|](Txt: Text) Results: array[2] of Integer
    var
        Ok: Boolean;
    begin
        Ok := Evaluate(Results[1], Txt);
    end;

    procedure [|BuildInLeftOperand|](No: Code[20]; Strict: Boolean) Result: Record MyTable
    var
        Ok: Boolean;
    begin
        Ok := Result.Get(No) and Strict;
    end;
}
