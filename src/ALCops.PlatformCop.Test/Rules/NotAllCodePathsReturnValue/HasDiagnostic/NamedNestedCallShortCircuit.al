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
    procedure [|BuildInAssignmentValue|](No: Code[20]; Strict: Boolean) Result: Record MyTable
    var
        Ok: Boolean;
    begin
        Ok := Strict and Result.Get(No);
    end;

    procedure [|BuildInArgument|](No: Code[20]; Strict: Boolean) Result: Record MyTable
    begin
        Message(Format(Strict or Result.Get(No)));
    end;
}
