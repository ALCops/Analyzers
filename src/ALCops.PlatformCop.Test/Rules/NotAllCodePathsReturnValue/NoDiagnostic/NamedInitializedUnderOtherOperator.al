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
    procedure [|BuildUnderComparison|](No: Code[20]; A: Boolean; B: Boolean) Result: Record MyTable
    var
        Ok: Boolean;
    begin
        Ok := Result.Get(No) = (A or B);
    end;

    procedure [|BuildInRightOperand|](No: Code[20]; A: Boolean; B: Boolean) Result: Record MyTable
    var
        Ok: Boolean;
    begin
        Ok := (A and B) <> Result.Get(No);
    end;

    procedure [|BuildUnderConcatenation|](No: Code[20]; A: Boolean; B: Boolean) Result: Record MyTable
    begin
        Message(Format(A or B) + Format(Result.Get(No)));
    end;
}
