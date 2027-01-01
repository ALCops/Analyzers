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
    procedure [|ReadInAssignmentValue|]() Result: Record MyTable
    var
        Ok: Boolean;
    begin
        Ok := Check(Result);
    end;

    procedure [|ReadInArgument|]() Result: Record MyTable
    begin
        Message(Format(Check(Result)));
    end;

    procedure [|ReadElementInArgument|]() Results: array[2] of Integer
    begin
        Message(Format(Results[1]));
    end;

    local procedure Check(MyTable: Record MyTable): Boolean
    begin
        exit(MyTable.Counter = 1);
    end;
}
